using System.Windows;

namespace Task3.Services
{
    public interface IWindowService
    {
        void OpenWindow(Window window, Window? lastWindow);
    }
}
