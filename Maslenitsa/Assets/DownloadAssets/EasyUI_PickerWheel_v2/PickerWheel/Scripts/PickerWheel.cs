using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace EasyUI.PickerWheelUI {

    public sealed class PickerWheel : MonoBehaviour {
        public event Action SpinStarted;
        public event Action<WheelPiece> SpinEnded;

        public bool IsSpinning { get { return _isSpinning; } }

        [SerializeField] private SFXHandler _sFXHandler;

        [Header("References :")]
        [SerializeField] private GameObject linePrefab;
        [SerializeField] private Transform linesParent;

        [Space]
        [SerializeField] private Transform _pickerWheelTransform;
        [SerializeField] private Transform _wheelCircle;
        [SerializeField] private WheelPiece _wheelPiecePrefab;
        [SerializeField] private Transform _wheelPiecesParent;

        [Space]
        [Header("Picker wheel settings :")]
        [Range(1, 20)] public int spinDuration = 8;
        [SerializeField, Range(.2f, 2f)] private float wheelSize = 1f;

        [Space]
        [Header("Picker wheel pieces :")]
        [SerializeField] private WheelPieceConfigs _wheelPieceConfigs;

        private List<WheelPiece> _wheelPieces = new List<WheelPiece>();
        private bool _isSpinning = false;

        private Vector2 pieceMinSize = new Vector2(81f, 146f);
        private Vector2 pieceMaxSize = new Vector2(144f, 213f);
        private int piecesMin = 2;
        private int piecesMax = 12;

        private float pieceAngle;
        private float halfPieceAngle;
        private float halfPieceAngleWithPaddings;

        private double accumulatedWeight;
        private System.Random rand = new System.Random();

        private List<int> nonZeroChancesIndices = new List<int>();
        private bool _isIndicatorOnTheLine;

        private float WheelPiecesLength => _wheelPieceConfigs.Configs.Count;

        private void Start() {

            pieceAngle = 360 / WheelPiecesLength;
            halfPieceAngle = pieceAngle / 2f;
            halfPieceAngleWithPaddings = halfPieceAngle - (halfPieceAngle / 4f);

            PreparationPrefab();
            Generate();
            CalculateWeightsAndIndices();

            if (nonZeroChancesIndices.Count == 0)
                Debug.LogError("You can't set all pieces chance to zero");

            _sFXHandler.Init();
        }


        private void PreparationPrefab() {
            _wheelPiecePrefab = InstantiatePiece();

            RectTransform rt = _wheelPiecePrefab.Holder;
            float pieceWidth = Mathf.Lerp(pieceMinSize.x, pieceMaxSize.x, 1f - Mathf.InverseLerp(piecesMin, piecesMax, WheelPiecesLength));
            float pieceHeight = Mathf.Lerp(pieceMinSize.y, pieceMaxSize.y, 1f - Mathf.InverseLerp(piecesMin, piecesMax, WheelPiecesLength));

            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, pieceWidth);
            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, pieceHeight);

            _wheelPieces.Add(_wheelPiecePrefab);
        }

        private void Generate() {

            for (int i = 0; i < WheelPiecesLength; i++)
                DrawPiece(i);

            Destroy(_wheelPieces[0].gameObject);
        }

        private void DrawPiece(int index) {
            var config = _wheelPieceConfigs.Configs[index];
            var piece = InstantiatePiece();
            piece.Init(config);

            Transform pieceTrns = piece.transform.GetChild(0);
            pieceTrns.RotateAround(_wheelPiecesParent.position, Vector3.back, pieceAngle * index);

            //Line
            Transform lineTrns = Instantiate(linePrefab, linesParent.position, Quaternion.identity, linesParent).transform;
            lineTrns.RotateAround(_wheelPiecesParent.position, Vector3.back, (pieceAngle * index) + halfPieceAngle);

            _wheelPieces.Add(piece);
        }

        private WheelPiece InstantiatePiece() {
            return Instantiate(_wheelPiecePrefab, _wheelPiecesParent.position, Quaternion.identity, _wheelPiecesParent);
        }

        public void Spin() {
            if (_isSpinning == true)
                return;

            _isSpinning = true;
            SpinStarted?.Invoke();

            // Получаем случайный индекс на основе весов
            int index = GetRandomPieceIndex();
            WheelPiece piece = _wheelPieces[index];

            // Расчет угла для выбранного куска
            float targetAngle = -(pieceAngle * index);

            // Добавляем случайное смещение в пределах половины куска
            float randomOffset = UnityEngine.Random.Range(-halfPieceAngleWithPaddings, halfPieceAngleWithPaddings);
            float finalAngle = targetAngle + randomOffset;

            // Увеличиваем количество оборотов для плавного вращения
            int rotations = 10 + UnityEngine.Random.Range(0, 5); // 15-20 оборотов

            // Добавляем небольшой случайный угол для разнообразия остановок
            float extraSpin = UnityEngine.Random.Range(0f, 30f);

            // Целевая позиция с учетом оборотов
            Vector3 targetRotation = Vector3.back * (finalAngle + 360 * rotations + extraSpin);

            float prevAngle = _wheelCircle.eulerAngles.z;
            float currentAngle = prevAngle;

            _wheelCircle
                .DORotate(targetRotation, spinDuration, RotateMode.FastBeyond360) // Используем FastBeyond360
                .SetEase(Ease.OutCubic) // Исправляем Ease для более естественного замедления
                .OnUpdate(() => {
                    currentAngle = _wheelCircle.eulerAngles.z;
                    float diff = Mathf.Abs(Mathf.DeltaAngle(prevAngle, currentAngle));

                    if (diff >= halfPieceAngle) {
                        
                        if (_isIndicatorOnTheLine)
                            _sFXHandler.Play();

                        prevAngle = currentAngle;
                        _isIndicatorOnTheLine = !_isIndicatorOnTheLine;
                    }
                })
                .OnComplete(() => {
                    _isSpinning = false;
                    SpinEnded?.Invoke(piece);
                });
        }

        private int GetRandomPieceIndex() {
            // Суммируем все шансы
            float totalChance = 0f;
            foreach (var piece in _wheelPieces) {
                if (piece.Config != null) {
                    totalChance += piece.Config.Chance;
                }
            }

            // Генерируем случайное число
            float randomValue = UnityEngine.Random.Range(0f, totalChance);
            float cumulativeChance = 0f;

            // Находим индекс на основе кумулятивной суммы
            for (int i = 0; i < _wheelPieces.Count; i++) {
                if (_wheelPieces[i].Config == null) continue;

                cumulativeChance += _wheelPieces[i].Config.Chance;
                if (randomValue < cumulativeChance) {
                    return i;
                }
            }

            return 0; // fallback
        }

        private void CalculateWeightsAndIndices() {

            for (int i = 1; i < _wheelPieces.Count; i++) {
                WheelPiece piece = _wheelPieces[i];

                if (piece.Config != null) {
                    //add weights:
                    accumulatedWeight += piece.Config.Chance;
                    piece.SetWeight(accumulatedWeight);

                    //add index :
                    piece.SetIndex(i);

                    //save non zero chance indices:
                    if (piece.Config.Chance > 0)
                        nonZeroChancesIndices.Add(i);
                }
            }
        }

        private void OnValidate() {
            if (_pickerWheelTransform != null)
                _pickerWheelTransform.localScale = new Vector3(wheelSize, wheelSize, 1f);

            if (_wheelPieceConfigs.Configs.Count > piecesMax || _wheelPieceConfigs.Configs.Count < piecesMin)
                Debug.LogError("[ PickerWheelwheel ]  pieces length must be between " + piecesMin + " and " + piecesMax);
        }
    }
}