using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace john_rod
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Log(string text) =>
         txtOutput.AppendText(text + Environment.NewLine);

        // Форматирование для интерфейса (общего кода в IShape нет)
        private static string Describe(IShape s) =>
            $"{s.Name}: площадь = {s.Area():F2}, периметр = {s.Perimetr():F2}";

        private void btnAbstract_Click(object sender, EventArgs e)
        {
            double r = (double)nudRadius.Value;
            double w = (double)nudWidht.Value;
            double h = (double)nudHeight.Value;

            ShapeBase[] shapes = { new CircleA(r), new RectangleA(w, h) };

            Log("=== Абстрактный класс ShapeBase ===");
            foreach (ShapeBase s in shapes)
                Log(s.GetInfo());  // общий метод базового класса
            Log("");
        }

        private void btnInterface_Click(object sender, EventArgs e)
        {
            double r = (double)nudRadius.Value;
            double w = (double)nudWidht.Value;
            double h = (double)nudHeight.Value;

            IShape[] shapes = { new Circlel(r), new Rectanglel(w,h) };

            Log("=== Интерфейс IShape ===");
            foreach (IShape s in shapes)
                Log(Describe(s));

            Log("--- Проверка способности IScalable (Scale(2)) ---");
            foreach (IShape s in shapes)
            {
                if (s is IScalable scalable)
                {
                    scalable.Scale(2);
                    Log("После масштабирования: " + Describe(s));
                }
                else
                {
                    Log($"{s.Name}: масштабирование не поддерживается");
                }
            }
            Log("");
        }

        private void btnClear_Click(object sender, EventArgs e) =>
            txtOutput.Clear();
}


}
