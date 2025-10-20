using System;
using System.Windows.Forms;
using System.Drawing; // Для роботи з кольорами та шрифтами

// 1. Створюємо клас, що наслідує Form
public class InteractiveForm : Form 
{
    private Button myButton;

    // Конструктор класу форми
    public InteractiveForm()
    {
        // 1. Налаштування форми
        this.Text = "Демонстрація Подій";
        this.Size = new Size(300, 200);
        this.StartPosition = FormStartPosition.CenterScreen;

        // 2. Створення та налаштування кнопки
        myButton = new Button();
        myButton.Text = "Наведи мишу";
        myButton.Location = new Point(50, 50);
        myButton.Size = new Size(180, 50);
        myButton.Font = new Font("Arial", 12, FontStyle.Bold);

        // 3. Прив'язка обробників подій
        // Подія MouseEnter: спрацьовує при наведенні курсору
        myButton.MouseEnter += new EventHandler(Button_MouseEnter); 
        
        // Подія Click: спрацьовує при натисканні
        myButton.Click += new EventHandler(Button_Click); 

        // 4. Додавання елемента на форму
        this.Controls.Add(myButton);
    }

    // Обробник Події MouseEnter (Наведення курсору)
    private void Button_MouseEnter(object sender, EventArgs e)
    {
        // Змінюємо текст кнопки, щоб показати, що подія спрацювала
        myButton.Text = "Натисни, щоб закрити!"; 
        myButton.BackColor = Color.LightCoral; // Змінюємо колір
    }

    // Обробник Події Click (Натискання кнопки)
    private void Button_Click(object sender, EventArgs e)
    {
        // Закриваємо поточну форму, що завершить програму
        this.Close();
    }
    // Точка Входу (Main)
    [STAThread] // Необхідно для коректної роботи WinForms
    public static int Main() 
    {
        // Створюємо екземпляр форми і запускаємо її цикл обробки повідомлень
        Application.Run(new InteractiveForm());
        return 0;
    }
}