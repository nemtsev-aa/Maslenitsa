using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public static class UIButtonTweens {
    /// <summary>
    /// Запускает пульсацию кнопки (Scale)
    /// </summary>
    /// <param name="button">Кнопка для анимации</param>
    /// <param name="duration">Длительность одного цикла (в секундах)</param>
    /// <param name="scaleAmount">Множитель масштаба (1.1 = увеличение на 10%)</param>
    /// <param name="loops">Количество повторений (-1 = бесконечно)</param>
    /// <param name="ease">Тип плавности анимации</param>
    public static void PulseButton(Button button,
                                   float duration = 0.5f,
                                   float scaleAmount = 1.1f,
                                   int loops = -1,
                                   Ease ease = Ease.InOutSine) {

        if (button == null || button.transform == null) return;

        // Убиваем предыдущую анимацию на этом объекте
        button.transform.DOKill();

        // Записываем исходный масштаб
        Vector3 originalScale = button.transform.localScale;
        Vector3 targetScale = originalScale * scaleAmount;

        // Создаем последовательность
        Sequence pulseSequence = DOTween.Sequence();

        // Цикл: Увеличение -> Уменьшение
        pulseSequence.Append(button.transform.DOScale(targetScale, duration / 2).SetEase(ease));
        pulseSequence.Append(button.transform.DOScale(originalScale, duration / 2).SetEase(ease));

        // Настраиваем повторения и обновление
        pulseSequence.SetLoops(loops, LoopType.Yoyo)
                     .SetUpdate(true); // Важно для UI, чтобы работало даже в паузе (если нужно)
    }

    /// <summary>
    /// Останавливает пульсацию кнопки
    /// </summary>
    public static void StopPulseButton(Button button) {
        if (button == null || button.transform == null) return;

        button.transform.DOKill();
        // Возвращаем нормальный масштаб
        button.transform.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutBack);
    }
}


