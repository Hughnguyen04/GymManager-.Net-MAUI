using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace GymManager.ViewModels
{
    /// <summary>
    /// BaseViewModel chuẩn MVVM cho MAUI.
    /// Hỗ trợ INotifyPropertyChanged và SetProperty để tự động cập nhật UI.
    /// Có thể kế thừa cho User, Member, Login, AddMember, ViewManager.
    /// </summary>
    public class BaseViewModel : INotifyPropertyChanged
    {
        // Sự kiện thông báo UI khi property thay đổi
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Gọi khi property thay đổi để UI tự cập nhật
        /// </summary>
        /// <param name="name">Tên property</param>
        protected void OnPropertyChanged([CallerMemberName] string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        /// <summary>
        /// Kiểm tra giá trị mới và cũ, nếu khác sẽ gán và thông báo UI
        /// </summary>
        /// <typeparam name="T">Kiểu dữ liệu</typeparam>
        /// <param name="backingStore">Field private của property</param>
        /// <param name="value">Giá trị mới</param>
        /// <param name="propertyName">Tên property</param>
        /// <returns>true nếu có thay đổi, false nếu không thay đổi</returns>
        protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(backingStore, value))
                return false;

            backingStore = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        /// <summary>
        /// Helper gọi lại OnPropertyChanged cho tất cả property nếu cần reload dữ liệu UI
        /// </summary>
        /// <param name="propertyNames">Danh sách property cần refresh, nếu null thì refresh tất cả</param>
        protected void RefreshProperties(params string[] propertyNames)
        {
            if (propertyNames == null || propertyNames.Length == 0)
            {
                // Nếu không truyền tên property, gọi OnPropertyChanged cho tất cả
                OnPropertyChanged(null);
            }
            else
            {
                foreach (var name in propertyNames)
                {
                    OnPropertyChanged(name);
                }
            }
        }
    }
}
