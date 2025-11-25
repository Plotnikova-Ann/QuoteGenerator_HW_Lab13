using System;
using System.Collections.Generic;
using System.Windows;

namespace QuoteGenerator
{
    public partial class MainWindow : Window
    {
        private List<string> quotes;
        private Random random;
        public MainWindow()
        {
            InitializeComponent();
            random = new Random();
            quotes = new List<string>
            {
                "Когда Стегхэм говорит «Hello World», мир отвечает «Простите, сэр».",
                "Чак Норрис не спит. Он ждёт.",
                "Я не стараюсь быть лучше всех. Я стараюсь быть лучше, чем вчерашний я.",
                "Упади семь раз и восемь раз поднимись.",
                "Код — как поэзия. Он должен быть коротким, красивым и содержательным.",
                "Не бойся совершенства. Тебе его никогда не достичь.",
                "Единственный способ сделать большую работу — полюбить её.",
                "Всё, что вы можете вообразить — реально."
            };
        }
        private void NewQuoteButton_Click(object sender, RoutedEventArgs e)
        {
            int index = random.Next(quotes.Count);
            QuoteTextBlock.Text = quotes[index];
        }
    }
}