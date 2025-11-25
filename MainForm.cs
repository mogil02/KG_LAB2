using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace KG_lr2
{
    public partial class MainForm : Form
    {
        private List<Polygon> polygons;
        private Bitmap sceneBitmap;
        private Bitmap originalBitmap; // Для хранения исходного изображения
        private const int sceneSize = 512;
        private Color[] colors = new Color[] 
        { 
            Color.Black, Color.Blue, Color.Green, 
            Color.DarkCyan, Color.Red, Color.DarkMagenta, Color.Goldenrod 
        };
        private int currentColorIndex = 0;

        public MainForm()
        {
            InitializeComponent();
            polygons = new List<Polygon>();
            sceneBitmap = new Bitmap(sceneSize, sceneSize);
            originalBitmap = new Bitmap(sceneSize, sceneSize);
            ClearBitmap();
        }

        private void ClearBitmap()
        {
            using (Graphics g = Graphics.FromImage(sceneBitmap))
            {
                g.Clear(Color.White);
            }
            using (Graphics g = Graphics.FromImage(originalBitmap))
            {
                g.Clear(Color.White);
            }
            pictureBox.SceneImage = sceneBitmap;
        }

        private void buttonLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.InitialDirectory = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), @"..\..\data"));
                openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
                openFileDialog.FilterIndex = 1;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        Polygon polygon = new Polygon(openFileDialog.FileName, currentColorIndex);
                        polygons.Add(polygon);
                        currentColorIndex = (currentColorIndex + 1) % colors.Length;
                        
                        // Рисуем многоугольник на обоих bitmap
                        DrawPolygon(polygon, sceneBitmap);
                        DrawPolygon(polygon, originalBitmap);
                        
                        pictureBox.SceneImage = sceneBitmap;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка загрузки файла: {ex.Message}", "Ошибка", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void DrawPolygon(Polygon polygon, Bitmap bitmap)
        {
            using (Graphics g = Graphics.FromImage(bitmap))
            using (Pen pen = new Pen(colors[polygon.ColorIndex], 1))
            {
                foreach (Edge edge in polygon.Edges)
                {
                    Point3D p1 = edge.P1;
                    Point3D p2 = edge.P2;
                    g.DrawLine(pen, p1.X, p1.Y, p2.X, p2.Y);
                }
            }
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            polygons.Clear();
            currentColorIndex = 0;
            ClearBitmap();
        }

        private void buttonIntervalAlgorithm_Click(object sender, EventArgs e)
        {
            if (polygons.Count == 0)
            {
                MessageBox.Show("Загрузите хотя бы один многоугольник", "Информация", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                IntervalScanlineAlgorithm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выполнения алгоритма: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonShowOriginal_Click(object sender, EventArgs e)
        {
            // Восстанавливаем исходное изображение с фигурами
            pictureBox.SceneImage = originalBitmap;
        }

        private void IntervalScanlineAlgorithm()
        {
            Bitmap resultBitmap = new Bitmap(sceneSize, sceneSize);
            using (Graphics g = Graphics.FromImage(resultBitmap))
            {
                g.Clear(Color.White);
            }

            // Вычисляем уравнения плоскостей для всех полигонов
            foreach (var polygon in polygons)
            {
                polygon.CalculatePlaneEquation();
            }

            float[,] Buffer = new float[sceneSize, sceneSize];
            for (int y = 0; y < sceneSize; y++)
                for (int x = 0; x < sceneSize; x++)
                    Buffer[x, y] = float.MinValue;

            // Обрабатываем каждую сканирующую строку
            for (int y = 0; y < sceneSize; y++)
            {
                // Список активных интервалов для текущей строки
                List<ScanInterval> intervals = new List<ScanInterval>();

                // Для каждого полигона находим пересечения с текущей строкой
                foreach (var polygon in polygons)
                {
                    var polygonIntervals = GetPolygonIntervals(polygon, y);
                    intervals.AddRange(polygonIntervals);
                }

                // Сортируем интервалы по X
                intervals.Sort((a, b) => a.XStart.CompareTo(b.XStart));

                // Обрабатываем интервалы
                ProcessIntervals(intervals, y, Buffer, resultBitmap);
            }

            pictureBox.SceneImage = resultBitmap;
        }

        private List<ScanInterval> GetPolygonIntervals(Polygon polygon, int scanlineY)
        {
            List<ScanInterval> intervals = new List<ScanInterval>();
            List<float> intersections = new List<float>();

            // Находим все пересечения ребер полигона с текущей строкой сканирования
            foreach (var edge in polygon.Edges)
            {
                Point3D p1 = edge.P1;
                Point3D p2 = edge.P2;

                // Упорядочиваем точки по Y
                if (p1.Y > p2.Y)
                {
                    var temp = p1;
                    p1 = p2;
                    p2 = temp;
                }

                // Проверяем, пересекает ли ребро текущую строку сканирования
                if (scanlineY >= p1.Y && scanlineY <= p2.Y && p1.Y != p2.Y)
                {
                    // Вычисляем X-координату пересечения
                    float t = (scanlineY - p1.Y) / (p2.Y - p1.Y);
                    float x = p1.X + t * (p2.X - p1.X);
                    float z = p1.Z + t * (p2.Z - p1.Z);

                    intersections.Add(x);
                    
                    // Для каждого пересечения сохраняем информацию о полигоне и Z-координате
                    intervals.Add(new ScanInterval 
                    { 
                        XStart = x, 
                        Polygon = polygon,
                        Z = z
                    });
                }
            }

            // Если у нас есть 2 пересечения, создаем интервал
            if (intersections.Count >= 2)
            {
                intersections.Sort();
                
                // Создаем интервалы между пересечениями
                for (int i = 0; i < intersections.Count - 1; i += 2)
                {
                    float x1 = intersections[i];
                    float x2 = intersections[i + 1];
                    
                    // Вычисляем Z в середине интервала для определения видимости
                    float midX = (x1 + x2) / 2;
                    float midZ = polygon.GetZAtPoint(midX, scanlineY);
                    
                    intervals.Add(new ScanInterval
                    {
                        XStart = x1,
                        XEnd = x2,
                        Polygon = polygon,
                        Z = midZ
                    });
                }
            }

            return intervals;
        }

        private void ProcessIntervals(List<ScanInterval> intervals, int scanlineY, float[,] Buffer, Bitmap resultBitmap)
        {
            // Сортируем интервалы по X
            intervals.Sort((a, b) => a.XStart.CompareTo(b.XStart));

            // Обрабатываем каждый интервал
            for (int i = 0; i < intervals.Count; i++)
            {
                var interval = intervals[i];
                
                if (interval.XEnd > interval.XStart) // Это настоящий интервал (а не просто точка пересечения)
                {
                    int xStart = (int)Math.Max(0, Math.Floor(interval.XStart));
                    int xEnd = (int)Math.Min(sceneSize - 1, Math.Ceiling(interval.XEnd));
                    
                    // Обрабатываем каждый пиксель в интервале
                    for (int x = xStart; x <= xEnd; x++)
                    {
                        if (x >= 0 && x < sceneSize)
                        {
                            // Вычисляем Z-координату для текущего пикселя
                            float z = interval.Polygon.GetZAtPoint(x, scanlineY);
                            
                            // Сравниваем с буфером
                            if (z > Buffer[x, scanlineY])
                            {
                                Buffer[x, scanlineY] = z;
                                resultBitmap.SetPixel(x, scanlineY, colors[interval.Polygon.ColorIndex]);
                            }
                        }
                    }
                }
            }
        }

        // Вспомогательный класс для представления интервалов сканирования
        private class ScanInterval
        {
            public float XStart { get; set; }
            public float XEnd { get; set; }
            public Polygon Polygon { get; set; }
            public float Z { get; set; }
        }
    }
}