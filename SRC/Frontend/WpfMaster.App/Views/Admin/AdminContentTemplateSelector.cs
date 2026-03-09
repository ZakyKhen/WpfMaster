using System.Windows;
using System.Windows.Controls;
using WpfMaster.App.ViewModels.Admin;

namespace WpfMaster.App.Views.Admin
{
    public class AdminContentTemplateSelector : DataTemplateSelector
    {
        public DataTemplate? DashboardTemplate { get; set; }
        public DataTemplate? ProgressTemplate { get; set; }
        public DataTemplate? UsersTemplate { get; set; }

        public override DataTemplate? SelectTemplate(object item, DependencyObject container)
        {
            return item switch
            {
                AdminDashboardViewModel => DashboardTemplate,
                TeacherProgressViewModel => ProgressTemplate,
                AdminUsersViewModel => UsersTemplate,
                _ => base.SelectTemplate(item, container)
            };
        }
    }
}
