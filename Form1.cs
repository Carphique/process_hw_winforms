using System.Diagnostics;
using System.Reflection;

namespace process_hw_winforms
{
    public partial class Form1 : Form
    {
        private Process myProcess = new Process();
        public Form1()
        {
            InitializeComponent();

            LoadProcessList();
            DescribePerson();
        }

        private void DescribePerson()
        {
            try
            {
                // 1️ 
                Assembly asm = Assembly.Load(AssemblyName.GetAssemblyName("PersonLibrary.dll"));
                Module? mod = asm.GetModule("PersonLibrary.dll");

                if (mod == null)
                {
                    processTable.Text = " Модуль PersonLibrary.dll не найден!";
                    return;
                }

                processTable.Clear();

                // 2️ 
                processTable.Text += "Классы в DLL:\n";
                foreach (var type in mod.GetTypes())
                {
                    processTable.Text += $"{type.FullName}\n";
                }

                // 3️
                Type? personType = mod.GetType("PersonLibrary.Person");
                if (personType == null)
                {
                    processTable.Text += "\nКласс Person не найден!\n";
                    return;
                }

                processTable.Text += $"\nНайден класс: {personType.FullName}\n";

                // 4️ 
                object person = Activator.CreateInstance(personType, new object[] { "Єлизавета", "Щербатюк", 30 });

                // 5️ 
                string toStringResult = personType.GetMethod("ToString")?.Invoke(person, null)?.ToString() ?? "null";
                processTable.Text += $"\nToString(): {toStringResult}\n";

                // 6️ 
                processTable.Text += "\nМетоды класса Person:\n";
                foreach (var method in personType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                {
                    processTable.Text += $"- {method.Name}\n";
                }

                // 7️
                processTable.Text += "\nСвойства класса Person:\n";
                foreach (var prop in personType.GetProperties())
                {
                    processTable.Text += $"- {prop.Name}\n";
                }

                // 8️ 
                PropertyInfo? firstNameProp = personType.GetProperty("FirstName");
                if (firstNameProp != null)
                {
                    string firstName = firstNameProp.GetValue(person)?.ToString() ?? "(null)";
                    processTable.Text += $"\nFirstName: {firstName}\n";
                }

                // 9️ 
                PropertyInfo? ageProp = personType.GetProperty("Age");
                if (ageProp != null)
                {
                    ageProp.SetValue(person, 35);
                    string newToString = personType.GetMethod("ToString")?.Invoke(person, null)?.ToString() ?? "null";
                    processTable.Text += $"\nНовый возраст установлен! ToString(): {newToString}\n";
                }

                // 10 
                MethodInfo? printInfoMethod = personType.GetMethod("PrintInfo");
                if (printInfoMethod != null)
                {
                    processTable.Text += "\nМетод PrintInfo найден! Вызываем...\n";
                    string? result = printInfoMethod.Invoke(person, null)?.ToString();
                    processTable.Text += $"Результат PrintInfo(): {result}\n";
                }
                else
                {
                    processTable.Text += "\nМетод PrintInfo не найден!\n";
                }
            }
            catch (Exception ex)
            {
                processTable.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void LoadProcessList()
        {
            processTable.Clear();
            Process[] processes = Process.GetProcesses();

            processTable.Text += String.Format("{0, -28}{1, -10}\n", "Process name", "PID");
            foreach (var process in processes)
            {
                processTable.Text += String.Format("{0, -28}{1, -10}\n", process.ProcessName, process.Id);
            }
        }

        private void StartProcessfd_Click(object sender, EventArgs e)
        {
            myProcess.Start();
        }

        private void StopProcess_Click(object sender, EventArgs e)
        {
            myProcess.CloseMainWindow();
            myProcess.Close();
        }

        private void updateProcessList_Click(object sender, EventArgs e)
        {
            LoadProcessList();
        }
    }
}
