using CyberSecurityBot.Database;
using CyberSecurityChatbot;
using System.Windows;
using System.Windows.Controls;



namespace CyberSecurityBot
{
    public partial class MainWindow : Window
    {
        private string userName = "";

        private TaskRepository taskRepository = new TaskRepository();
        public MainWindow()
        {
            InitializeComponent();

            try
            {

                VoicePlayer.PlayGreeting();
            }
            catch
            {

            }
            {
                //Display logo
                UIHelper.showLogo(ChatDisplay);

                //Ask for user's name
                AskUserName();

                LoadTasks();

                StartQuiz();
            }
        }

        private void AskUserName()
        {
            userName = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter your name: ",
                "CyberSecurity Chatbot",
                ""
                );
            if (string.IsNullOrWhiteSpace(userName))
                userName = "User";

            MemoryManager.userName = userName;

            UIHelper.showWelcomeMessage(ChatDisplay, userName);
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            string input = UserInput.Text;
            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Please enter a message.");
                return;
            }

            //Display user's message
            UIHelper.DisplayUserMessage(ChatDisplay, input);

            string response;

            //Exit
            if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                Application.Current.Shutdown();
                return;
            }

            //Quiz command
            else if (input.ToLower().Contains("quiz"))
            {
                response = "Please open the Cyber Quiz tab to start the quiz.";

                try
                {
                    ActivityLogService.Add("Quiz requested");
                }
                catch { }
            }

            //Task command
            else if (input.ToLower().Contains("task"))
            {
                response = "Please open the Task Assistant tab to manage your tasks.";

                try
                {
                    ActivityLogService.Add("Task Assistant opened");
                }
                catch { }
            }

            //Activity Log command
            else if (input.ToLower().Contains("activity"))
            {
                response = "Open the Activity Log tab to view your recent actions.";
                try
                {
                    ActivityLogService.Add("Viewed activity log");
                } catch { }
            }

            else
            {
                response = ResponseManager.GetResponse(input);
            }

            UIHelper.DisplayBotMessage(ChatDisplay, response);

            UserInput.Clear();

            ChatDisplay.ScrollToEnd();

        }


        //Task Assistant

        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Button clicked");

            {
                try { 
                if (string.IsNullOrWhiteSpace(txtTaskTitle.Text))
                {
                    MessageBox.Show("Please enter a task title.");
                    return;
                }

                TaskItem task = new TaskItem
                {
                    Title = txtTaskTitle.Text,
                    Description = txtDescription.Text,
                    ReminderDate = dpReminder.SelectedDate,
                    IsCompleted = false,
                };

                taskRepository.AddTask(task);

                ActivityLogService.Add("Task Added: " + task.Title);

                LoadTasks();

                LoadActivity();

                txtTaskTitle.Clear();
                txtDescription.Clear();
                dpReminder.SelectedDate = null;

                MessageBox.Show("Task added successfully.");
            }
                catch(Exception ex) {
                    MessageBox.Show(ex.ToString());
                }
            }
        }

        private void LoadActivity()
        {
            ActivityList.ItemsSource = null;
            ActivityList.ItemsSource = ActivityLogService.GetActivities();
        }

        private void CompleteTask_Click(Object sender, RoutedEventArgs e)
        {
            if (TaskGrid.SelectedItem== null)
            {
                MessageBox.Show("Select a task first.");
                return;
            }
            TaskItem task = (TaskItem)TaskGrid.SelectedItem;

            taskRepository.CompleteTask(task.Id);

            ActivityLogService.Add("Completed Task: " + task.Title);

            LoadTasks();
        }

        private void DeleteTask_Click(object sender, RoutedEventArgs e) {
            if (TaskGrid.SelectedItem == null)
            {
                MessageBox.Show("Select a task first.");
                return;
            }
            TaskItem task = (TaskItem)TaskGrid.SelectedItem;

            taskRepository.DeleteTask(task.Id);

            ActivityLogService.Add("Deleted Task: " + task.Title);

            LoadTasks();
        }
        private void LoadTasks()
        {
            try
            {
                TaskGrid.ItemsSource = taskRepository.GetTasks();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        //-----Quiz-----

        private int currentQuestion = 0;
        private int score = 0;

        private void StartQuiz()
        {
            currentQuestion = 0;
            score = 0;

            LoadQuestion();
            
        }
        private void LoadQuestion()
        {
            QuizQuestion question = QuizService.GetQuestion(currentQuestion);

            if (question == null)
            {
                MessageBox.Show($"Quiz Finished!\n\nScore: {score}/{QuizService.QuestionCount()}");


                ActivityLogService.Add($"Quiz completed ({score}/{QuizService.QuestionCount()}");

                return;
            }

            QuestionText.Text = question.Question;

            AnswerA.Content = question.Options[0];
            AnswerB.Content = question.Options[1];
            AnswerC.Content = question.Options[2];
            AnswerD.Content = question.Options[3];

            ScoreText.Text = $"Score: {score}";
        }

        private void Answer_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;

            int answer = 0;

            if (button == AnswerA) answer = 0;
            if (button == AnswerB) answer = 1;
            if (button == AnswerC) answer = 2;
            if (button == AnswerD) answer = 3;

            if (QuizService.CheckAnswer(currentQuestion, answer))
            {
                score++;

                MessageBox.Show("Correct!");
            }
            else
            {
                MessageBox.Show("Incorrect.");
            }

            currentQuestion++;

            LoadQuestion();

        }

    }
}

            