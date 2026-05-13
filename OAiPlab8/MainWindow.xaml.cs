using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;

namespace OAiPlab8
{
    public partial class MainWindow : Window
    {
        private Queue<string> taskQueue = new Queue<string>();

        public MainWindow()
        {
            InitializeComponent();
            CommandInput.Focus();
        }

        private void CommandInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                string commandLine = CommandInput.Text.Trim();
                if (string.IsNullOrEmpty(commandLine))
                    return;

                CommandInput.Clear();
                ProcessCommand(commandLine);
            }
        }

        private void ProcessCommand(string commandLine)
        {
            string[] parts = commandLine.Split(new[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
            string cmd = parts[0].ToLower();
            string arg = parts.Length > 1 ? parts[1] : null;

            try
            {
                switch (cmd)
                {
                    case "submit":
                        if (string.IsNullOrEmpty(arg))
                            throw new ArgumentException("Укажите имя задачи: submit <task>");
                        taskQueue.Enqueue(arg);
                        Log($"submit {arg}");
                        break;

                    case "run":
                        if (taskQueue.Count == 0)
                            throw new InvalidOperationException("Очередь пуста");
                        string executed = taskQueue.Dequeue();
                        Log($"run -> {executed}");
                        break;

                    case "head":
                        if (taskQueue.Count == 0)
                            throw new InvalidOperationException("Очередь пуста");
                        string first = taskQueue.Peek();
                        Log($"head -> {first}");
                        break;

                    case "clear":
                        taskQueue.Clear();
                        Log("clear");
                        break;

                    default:
                        throw new ArgumentException($"Неизвестная команда: {cmd}");
                }

                UpdateQueueDisplay();
            }
            catch (Exception ex)
            {
                Log($"Ошибка: {ex.Message}");
            }
        }

        private void Log(string message)
        {
            HistoryLog.AppendText($"> {message}{Environment.NewLine}");
            HistoryLog.ScrollToEnd();
        }

        private void UpdateQueueDisplay()
        {
            TaskQueueDisplay.Items.Clear();
            if (taskQueue.Count == 0)
            {
                TaskQueueDisplay.Items.Add("-- очередь пуста --");
            }
            else
            {
                int index = 1;
                foreach (string task in taskQueue)
                {
                    TaskQueueDisplay.Items.Add($"{index++}. {task}");
                }
            }
        }
    }
}