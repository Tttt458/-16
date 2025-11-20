using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Fractals
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnBinaryTree_Click(object sender, RoutedEventArgs e)
        {
            BinaryTreeWindow binaryTreeWindow = new BinaryTreeWindow();
            binaryTreeWindow.Show();
        }
        private void BtnSnowFlake_Click(object sender, RoutedEventArgs e)
        {
            SnowFlakeWindow snowFlakeWindow = new SnowFlakeWindow();
            snowFlakeWindow.Show();
        }
        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }

 
    public class BinaryTreeWindow : Window
    {
        private int depth = 0;
        private int frameCounter = 0;
        private double lengthScale = 0.75;
        private double deltaTheta = Math.PI / 5;
        private Canvas canvas;
        private TextBlock tbLabel;

        public BinaryTreeWindow()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Title = "Бинарное дерево - Фрактал";
            this.Width = 600;
            this.Height = 500;
            this.Background = new LinearGradientBrush(
                Colors.LightYellow,
                Colors.White,
                45);

            StackPanel mainPanel = new StackPanel();

  
            StackPanel controlPanel = new StackPanel()
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(5)
            };

            Button btnStart = new Button()
            {
                Name = "btnStart",
                Content = "Старт",
                Width = 100,
                FontWeight = FontWeights.Bold,
                FontSize = 16,
                Background = Brushes.LightGreen
            };
            btnStart.Click += BtnStart_Click;

            tbLabel = new TextBlock()
            {
                Name = "tbLabel",
                Margin = new Thickness(20, 5, 0, 0),
                FontSize = 14,
                VerticalAlignment = VerticalAlignment.Center
            };

            controlPanel.Children.Add(btnStart);
            controlPanel.Children.Add(tbLabel);


            canvas = new Canvas()
            {
                Name = "canvas",
                Width = 400,
                Height = 400,
                Margin = new Thickness(5),
                Background = Brushes.White
            };

            mainPanel.Children.Add(controlPanel);
            mainPanel.Children.Add(canvas);

            this.Content = mainPanel;
        }

        private void BtnStart_Click(object sender, RoutedEventArgs e)
        {
            if (canvas != null) canvas.Children.Clear();
            if (tbLabel != null) tbLabel.Text = "";

            frameCounter = 0;
            depth = 1;

            CompositionTarget.Rendering += StartAnimation;
        }

        private void StartAnimation(object sender, EventArgs e)
        {
            frameCounter += 1;

            if (frameCounter % 60 == 0)
            {
                if (canvas != null && tbLabel != null)
                {
                    canvas.Children.Clear();

                    DrawBinaryTree(canvas, depth,
                        new Point(canvas.Width / 2, 0.83 * canvas.Height),
                        0.2 * canvas.Width, -Math.PI / 2);

                    string str = $"Бинарное дерево - Глубина = {depth}";
                    tbLabel.Text = str;

                    
                    depth += 1;

                    if (depth > 10)
                    {
                        tbLabel.Text = "Бинарное дерево - Глубина = 10. Стоп";
                        CompositionTarget.Rendering -= StartAnimation;
                   
                    }
                }
            }
        }

        private void DrawBinaryTree(Canvas canvas, int depth, Point pt, double length, double theta)
        {
            double x1 = pt.X + length * Math.Cos(theta);
            double y1 = pt.Y + length * Math.Sin(theta);

            Line line = new Line();
            line.Stroke = Brushes.Blue;
            line.StrokeThickness = 2;
            line.X1 = pt.X;
            line.Y1 = pt.Y;
            line.X2 = x1;
            line.Y2 = y1;
            canvas.Children.Add(line);

            if (depth > 1)
            {
                DrawBinaryTree(canvas, depth - 1,
                    new Point(x1, y1),
                    length * lengthScale, theta + deltaTheta);
                DrawBinaryTree(canvas, depth - 1,
                    new Point(x1, y1),
                    length * lengthScale, theta - deltaTheta);
            }
        }
    }

    public class SnowFlakeWindow : Window
    {
        private double distanceScale = 1.0 / 3;
        private double[] dTheta = new double[4] { 0, Math.PI / 3, -2 * Math.PI / 3, Math.PI / 3 };
        private Polyline pl = new Polyline();
        private Point snowflakePoint = new Point();
        private double snowflakeSize;
        private int depth = 0;
        private int frameCounter = 0;
        private Canvas canvas;
        private TextBlock tbLabel;

        public SnowFlakeWindow()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Title = "Снежинка - Фрактал";
            this.Width = 600;
            this.Height = 500;
            this.Background = new LinearGradientBrush(
                Colors.LightCyan,
                Colors.White,
                45);

            StackPanel mainPanel = new StackPanel();

           
            StackPanel controlPanel = new StackPanel()
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(5)
            };

            Button btnStart = new Button()
            {
                Name = "btnStart",
                Content = "Старт",
                Width = 100,
                FontWeight = FontWeights.Bold,
                FontSize = 16,
                Background = Brushes.LightSalmon
            };
            btnStart.Click += BtnStart_Click;

            tbLabel = new TextBlock()
            {
                Name = "tbLabel",
                Margin = new Thickness(20, 5, 0, 0),
                FontSize = 14,
                VerticalAlignment = VerticalAlignment.Center
            };

            controlPanel.Children.Add(btnStart);
            controlPanel.Children.Add(tbLabel);

            canvas = new Canvas()
            {
                Name = "canvas",
                Width = 400,
                Height = 400,
                Margin = new Thickness(5),
                Background = Brushes.White
            };

          
            double ysize = 0.8 * canvas.Height / (Math.Sqrt(3) * 4 / 3);
            double xsize = 0.8 * canvas.Width / 2;
            double size = 0;
            if (ysize < xsize)
                size = ysize;
            else
                size = xsize;
            snowflakeSize = 2 * size;

            pl.Stroke = Brushes.Blue;
            pl.StrokeThickness = 1;

            mainPanel.Children.Add(controlPanel);
            mainPanel.Children.Add(canvas);

            this.Content = mainPanel;
        }

        private void BtnStart_Click(object sender, RoutedEventArgs e)
        {
            if (canvas != null)
            {
                canvas.Children.Clear();
                canvas.Children.Add(pl);
            }
            if (tbLabel != null) tbLabel.Text = "";

            frameCounter = 0;
            depth = 0;

            CompositionTarget.Rendering += StartAnimation;
        }

        private void StartAnimation(object sender, EventArgs e)
        {
            frameCounter += 1;

            if (frameCounter % 60 == 0)
            {
                if (canvas != null && tbLabel != null && pl != null)
                {
                    pl.Points.Clear();
                    DrawSnowFlake(canvas, snowflakeSize, depth);

                    string str = $"Снежинка - Глубина = {depth}";
                    tbLabel.Text = str;


                    depth += 1;

                    if (depth > 5)
                    {
                        tbLabel.Text = "Снежинка - Глубина = 5. Стоп";
                        CompositionTarget.Rendering -= StartAnimation;
                      
                    }
                }
            }
        }

        private void SnowFlakeEdge(int depth, double theta, double distance)
        {
            Point pt = new Point();
            if (depth <= 0)
            {
                pt.X = snowflakePoint.X + distance * Math.Cos(theta);
                pt.Y = snowflakePoint.Y + distance * Math.Sin(theta);
                pl.Points.Add(pt);
                snowflakePoint = pt;
                return;
            }
            distance *= distanceScale;
            for (int j = 0; j < 4; j++)
            {
                theta += dTheta[j];
                SnowFlakeEdge(depth - 1, theta, distance);
            }
        }

        private void DrawSnowFlake(Canvas canvas, double length, int depth)
        {
            double xmid = canvas.Width / 2;
            double ymid = canvas.Height / 2;
            Point[] pta = new Point[4];

            pta[0] = new Point(xmid, ymid + length / 2 * Math.Sqrt(3) * 2 / 3);
            pta[1] = new Point(xmid + length / 2, ymid - length / 2 * Math.Sqrt(3) / 3);
            pta[2] = new Point(xmid - length / 2, ymid - length / 2 * Math.Sqrt(3) / 3);
            pta[3] = pta[0];

            pl.Points.Add(pta[0]);

            for (int j = 1; j < pta.Length; j++)
            {
                double x1 = pta[j - 1].X;
                double y1 = pta[j - 1].Y;
                double x2 = pta[j].X;
                double y2 = pta[j].Y;
                double dx = x2 - x1;
                double dy = y2 - y1;
                double theta = Math.Atan2(dy, dx);
                snowflakePoint = new Point(x1, y1);
                SnowFlakeEdge(depth, theta, length);
            }
        }
    }
}