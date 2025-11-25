using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace KG_lr2
{
    public class Point3D
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }

        public Point3D(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public Point3D(Point3D inp)
        {
            X = inp.X;
            Y = inp.Y;
            Z = inp.Z;
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            Point3D p = (Point3D)obj;
            return Math.Abs(X - p.X) < 0.001f &&
                   Math.Abs(Y - p.Y) < 0.001f &&
                   Math.Abs(Z - p.Z) < 0.001f;
        }

        public override int GetHashCode()
        {
            return Tuple.Create(X, Y, Z).GetHashCode();
        }
    }

    public class Edge
    {
        public Point3D P1 { get; private set; }
        public Point3D P2 { get; private set; }

        public Edge(Point3D p1, Point3D p2)
        {
            P1 = p1;
            P2 = p2;
        }

        public Edge(Edge edge)
        {
            P1 = new Point3D(edge.P1);
            P2 = new Point3D(edge.P2);
        }
    }

    public class Polygon
    {
        public List<Edge> Edges { get; private set; }
        public List<Point3D> Points { get; private set; }
        public int ColorIndex { get; private set; }

        public float A { get; private set; }
        public float B { get; private set; }
        public float C { get; private set; }
        public float D { get; private set; }

        public Polygon(string filePath, int colorIndex)
        {
            Edges = new List<Edge>();
            Points = new List<Point3D>();
            ColorIndex = colorIndex;
            LoadFromFile(filePath);
        }

        private void LoadFromFile(string filePath)
        {
            try
            {
                using (StreamReader reader = new StreamReader(filePath))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] coordinates = line.Split(new char[] { ' ', '\t' },
                            StringSplitOptions.RemoveEmptyEntries);

                        if (coordinates.Length >= 6)
                        {
                            float x1 = float.Parse(coordinates[0]);
                            float y1 = float.Parse(coordinates[1]);
                            float z1 = float.Parse(coordinates[2]);
                            float x2 = float.Parse(coordinates[3]);
                            float y2 = float.Parse(coordinates[4]);
                            float z2 = float.Parse(coordinates[5]);

                            Point3D p1 = new Point3D(x1, y1, z1);
                            Point3D p2 = new Point3D(x2, y2, z2);

                            Edges.Add(new Edge(p1, p2));

                            if (!Points.Exists(p => p.X == p1.X && p.Y == p1.Y && p.Z == p1.Z))
                                Points.Add(p1);
                            if (!Points.Exists(p => p.X == p2.X && p.Y == p2.Y && p.Z == p2.Z))
                                Points.Add(p2);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка загрузки файла {filePath}: {ex.Message}");
            }
        }

        public void CalculatePlaneEquation()
        {
            if (Points.Count < 3)
                return;

            Point3D p1 = Points[0];
            Point3D p2 = Points[1];
            Point3D p3 = Points[2];

            float v1x = p2.X - p1.X;
            float v1y = p2.Y - p1.Y;
            float v1z = p2.Z - p1.Z;

            float v2x = p3.X - p1.X;
            float v2y = p3.Y - p1.Y;
            float v2z = p3.Z - p1.Z;

            A = v1y * v2z - v1z * v2y;
            B = v1z * v2x - v1x * v2z;
            C = v1x * v2y - v1y * v2x;
            D = -(A * p1.X + B * p1.Y + C * p1.Z);
        }

        public float GetZAtPoint(float x, float y)
        {
            if (Math.Abs(C) < 0.0001f)
                return 0;

            return (-A * x - B * y - D) / C;
        }
    }

    public class ScenePictureBox : PictureBox
    {
        private Image sceneImage;

        public Image SceneImage
        {
            get { return sceneImage; }
            set
            {
                sceneImage = value;
                this.Image = value;
                this.Invalidate();
            }
        }

        public ScenePictureBox()
        {
            this.SizeMode = PictureBoxSizeMode.Zoom;
        }
    }
}