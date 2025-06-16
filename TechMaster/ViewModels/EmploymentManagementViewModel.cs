using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using TechMaster.Data;
using TechMaster.Infrastructure.Commands;
using TechMaster.Infrastructure.Services;
using TechMaster.Models;
using TechMaster.Views.Pgs;

namespace TechMaster.ViewModels
{
    internal class EmploymentManagementViewModel : Base.BaseViewModel
    {
        private ObservableCollection<MasterViewModel> mastersList;
        public ObservableCollection<MasterViewModel> MastersList
        {
            get => mastersList; 
            private set => Set(ref mastersList, value);
        }

        private ObservableCollection<OrderViewModel> ordersList;
        public ObservableCollection<OrderViewModel > OrdersList
        {
            get => ordersList;
            private set => Set(ref ordersList, value);
        }

        private OrderViewModel selectedOrder;
        public OrderViewModel SelectedOrder 
        {
            get => selectedOrder;
            set => Set(ref selectedOrder, value);
        }
        private DateTime selectedDate;
        public DateTime SelectedDate
        {
            get => selectedDate;
            set 
            {
                Set(ref selectedDate, value);
                ReloadData();
            }
        }

        private EFDataService efDataService { get; }
        public RelatedCommand AssignOrderToMasterCommand { get; }
        public RelatedCommand EditAssignedOrderCommand { get; }
        public RelatedCommand DeleteAssignedOrderCommand { get; }
        public RelatedCommand PrintPdfCommand { get; }

        public EmploymentManagementViewModel()
        {
            efDataService = new EFDataService();
            selectedDate = DateTime.Now.Date;
            ReloadData();
            AssignOrderToMasterCommand = new RelatedCommand(OnAssignOrderToMasterCommandExecuted);
            EditAssignedOrderCommand = new RelatedCommand(OnEditAssignedOrderCommandExecuted);
            DeleteAssignedOrderCommand = new RelatedCommand(OnDeleteAssignedOrderCommandExecuted);
            PrintPdfCommand = new RelatedCommand(OnPrintPdfCommandExecuted);
        }
        public void ReloadData()
        {
            LoadMasters();
            LoadOrders();
        }
        private void LoadMasters()
        {
            ObservableCollection<Employee> mastersList = efDataService.GetMasters();
            ObservableCollection<MasterViewModel> masters = new ObservableCollection<MasterViewModel>();
            foreach (Models.Employee master in mastersList)
            {
                MasterViewModel masterCardViewModel = new MasterViewModel(master, SelectedDate);
                masters.Add(masterCardViewModel);
            }
            MastersList = new ObservableCollection<MasterViewModel>(masters.OrderBy(m => m.EmploymentValue));
        }
        private void LoadOrders()
        {
            ObservableCollection<Order> ordersList = efDataService.GetOrders();
            ObservableCollection<OrderViewModel> orders = new ObservableCollection<OrderViewModel>();
            foreach (Order order in ordersList)
            {
                OrderViewModel orderCardViewModel = new OrderViewModel(order);
                if(orderCardViewModel.OrderStatus == Data.OrderStatusList.GetOrderStatuses.Where(os => os.ID == 1).First())
                    orders.Add(orderCardViewModel);
            }
            OrdersList = new ObservableCollection<OrderViewModel>(orders.OrderBy(o => o.Order.Date));
        }

        private void OnAssignOrderToMasterCommandExecuted(object p)
        {
            MasterViewModel master = (MasterViewModel)p;
            if (selectedOrder == null)
            {
                MessageBox.Show("Выберите заказ!");
                return;
            }
            Views.Wnds.AssignOrderWnd addOrderFulfillmentWnd = new Views.Wnds.AssignOrderWnd(this, selectedOrder.Order, master, SelectedDate);
            addOrderFulfillmentWnd.ShowDialog();
        }
        private void OnEditAssignedOrderCommandExecuted(object p)
        {
            Tuple<MasterViewModel, OrderViewModel> tuple = p as Tuple<MasterViewModel, OrderViewModel>;
            MasterViewModel master = tuple.Item1;
            OrderViewModel order = tuple.Item2;
            if (order.OrderStatus.ID == 3 || order.OrderStatus.ID == 4 || order.OrderStatus.ID == 5)
            {
                MessageBox.Show($"Невозможно изменить назначение заказа со статусом '{order.OrderStatus.Name}'");
                return;
            }
            Views.Wnds.AssignOrderWnd addOrderFulfillmentWnd = new Views.Wnds.AssignOrderWnd(this, order.Order, master, SelectedDate);
            addOrderFulfillmentWnd.ShowDialog();
        }
        private void OnDeleteAssignedOrderCommandExecuted(object p)
        {
            Tuple<MasterViewModel, OrderViewModel> tuple = p as Tuple<MasterViewModel, OrderViewModel>;
            OrderViewModel order = tuple.Item2;
            if (order.OrderStatus.ID == 3 || order.OrderStatus.ID == 4 || order.OrderStatus.ID == 5)
            {
                MessageBox.Show($"Невозможно удалить назначение заказа со статусом '{order.OrderStatus.Name}'");
                return;
            }
            MessageBoxResult result = MessageBox.Show("Вы уверены?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.No)
                return;
            efDataService.DeleteOrderFulfillment(efDataService.GetOrderFulfillment().Where(of => of.OrderID == order.Order.ID).First());
            ReloadData();
        }

        private void OnPrintPdfCommandExecuted(object p)
        {
            PrintScheludePdf(mastersList, WorkingDay.StartWorkingDay, WorkingDay.EndWorkingDay);
            MessageBox.Show($"Расписание успешно сохранено в файл РасписаниеМастеров{selectedDate:dd.MM.yyyy}.pdf");
        }
        private void PrintScheludePdf(ObservableCollection<MasterViewModel> mastersList, TimeSpan startWorkingDay, TimeSpan endWorkingDay)
        {
            string outputPath = $"../../../../РасписанияМастеров/РасписаниеМастеров{selectedDate:dd.MM.yyyy}.pdf";

            string directory = System.IO.Path.GetDirectoryName(outputPath);
            if (!Directory.Exists(directory) && !string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            Document doc = new Document(PageSize.A4);
            FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None);
            PdfWriter writer = PdfWriter.GetInstance(doc, fs);
            
            doc.Open();
               
            string fontPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
            BaseFont baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

            Font titleFont = new Font(baseFont, 14, Font.BOLD);
            Font cellTitleFont = new Font(baseFont, 12, Font.BOLD);
            Font cellFont = new Font(baseFont, 12);
             
            Paragraph title = new Paragraph($"Расписание мастеров на {selectedDate:dd.MM.yyyy}", titleFont);
            title.Alignment = Element.ALIGN_CENTER;
            title.SpacingAfter = 15;
            doc.Add(title);

            PdfPTable table = new PdfPTable(mastersList.Count + 1);
            table.WidthPercentage = 100;
            float[] widths = new float[mastersList.Count + 1];
            widths[0] = 1.5f;
            for (int i = 1; i <= mastersList.Count; i++)
                widths[i] = 3f;
            table.SetWidths(widths);
            
            PdfPCell timeTitleCell = new PdfPCell(new Phrase("Время", cellTitleFont));
            table.AddCell(timeTitleCell);

            foreach (MasterViewModel master in mastersList)
            {
                PdfPCell masterCell = new PdfPCell(new Phrase(
                    $"{master.Master.Person.Surname} " +
                    $"{master.Master.Person.FirstName.First()}." +
                    $"{master.Master.Person.Patronymic.First()}.",
                    cellTitleFont));
                table.AddCell(masterCell);
            }
            for(TimeSpan time = startWorkingDay; time <= endWorkingDay; time += TimeSpan.FromMinutes(30))
            {
                table.AddCell(new PdfPCell(new Phrase(
                    $"{time:hh\\:mm}",
                    cellFont
                    )));
                foreach (MasterViewModel master in mastersList)
                {
                    OrderViewModel order = master.OrdersList.Where(o => o.StartTime <= (time + TimeSpan.FromMinutes(30)) && o.EndTime >= time).FirstOrDefault();
                    if (order == null)
                    {
                        table.AddCell(new PdfPCell(new Phrase("-")));
                        continue;
                    }
                    table.AddCell(new PdfPCell(new Phrase($"Заказ №{order.Order.ID:D9}",cellFont)));
                }
            }
            doc.Add(table);
            doc.Close();
        }
    }
}
