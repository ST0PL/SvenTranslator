using System.Windows;
using System.Windows.Media;

namespace SvenTranslator.UI
{
    static class TreeTools
    {
        public static T? FindVisualChild<T>(DependencyObject root) where T : DependencyObject
        {
            Queue<DependencyObject> queue = new();
            DependencyObject? current = null;
            queue.Enqueue(root);
            while (queue.Count > 0)
            {
                current = queue.Dequeue();
                var childrenCount = VisualTreeHelper.GetChildrenCount(current);
                for (int i = 0; i < childrenCount; i++)
                {
                    var child = VisualTreeHelper.GetChild(current, i);
                    if (child is T result)
                        return result;
                    queue.Enqueue(child);
                }
            }
            return null;
        }
    }
}
