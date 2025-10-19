using AlakzatJatek_Lib;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Shape = AlakzatJatek_Lib.Shape;
using WPFShape = System.Windows.Shapes.Shape;

namespace AlakzatJatek
{
    public partial class MainWindow : Window
    {
        private const int SHAPE_SIZE = 50;

        private ShapesGrid _shapesGrid = new();
        private string _filePath = string.Empty;

        public MainWindow() => InitializeComponent();

        private void SelectFileButton_Click(object sender, RoutedEventArgs e)
        {
            var fileDialog = new Microsoft.Win32.OpenFileDialog
            {
                DefaultExt = ".txt",
                FileName = "proba6rossz.txt",
                Filter = "Text fájlok (*.txt)|*.txt|Minden fájl (*.*)|*.*"
            };

            if (fileDialog.ShowDialog() != true) return;

            _filePath = fileDialog.FileName;
            DrawButton.IsEnabled = true;
        }

        private void DrawButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _shapesGrid = new ShapesGrid(File.ReadAllText(_filePath));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"A kiválasztott fájl nem megfelelő.: {ex.Message}",
                    "Hiba",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }

            DrawGrid();
        }

        private void ClickHandler(object sender, RoutedEventArgs e)
        {
            if (sender is not Border border) return;

            int col = Grid.GetColumn(border);
            int row = Grid.GetRow(border);

            int matchCount = _shapesGrid.CountSameShapeOrColor(row, col);

            MessageBox.Show(matchCount > 0
                    ? $"{matchCount} alakzat azonos színű vagy formájú."
                    : "Nincs azonos alak és szín a sorban és az oszlopban.",
                "Eredmény",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void DrawGrid()
        {
            SetUpGrid(_shapesGrid.Size);

            foreach (var item in _shapesGrid.AllShapes)
            {
                ShapesGrid.Children.Add(CreateItem(item));
            }
        }

        private Border CreateItem(Shape item)
        {
            var shape = CreateShape(item);

            var viewbox = new Viewbox
            {
                Width = SHAPE_SIZE,
                Height = SHAPE_SIZE,
                Stretch = Stretch.Uniform,
                Child = shape
            };

            var border = new Border
            {
                BorderBrush = Brushes.Black,
                BorderThickness = new Thickness(1),
                Width = 75,
                Height = 75,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Child = viewbox
            };

            border.MouseLeftButtonDown += ClickHandler;

            Grid.SetRow(border, item.Row);
            Grid.SetColumn(border, item.Column);

            return border;
        }

        private static WPFShape CreateShape(Shape item)
        {
            WPFShape shape = item.Type switch
            {
                Shape.ShapeType.Circle => new Ellipse { Width = SHAPE_SIZE, Height = SHAPE_SIZE },
                Shape.ShapeType.Square1 => new Rectangle { Width = SHAPE_SIZE, Height = SHAPE_SIZE },
                Shape.ShapeType.Triangle1 => new Polygon
                {
                    Points =
                    [
                        new Point(0, SHAPE_SIZE),
                        new Point(SHAPE_SIZE / 2.0, 0),
                        new Point(SHAPE_SIZE, SHAPE_SIZE)
                    ]
                },
                Shape.ShapeType.Ellipse => new Ellipse { Width = SHAPE_SIZE, Height = 30 },
                Shape.ShapeType.Square2 => new Rectangle
                {
                    Width = SHAPE_SIZE,
                    Height = SHAPE_SIZE,
                    LayoutTransform = new RotateTransform(45, SHAPE_SIZE / 2.0, SHAPE_SIZE / 2.0)
                },
                Shape.ShapeType.Triangle2 => new Polygon
                {
                    Points =
                    [
                        new Point(0, SHAPE_SIZE),
                        new Point(SHAPE_SIZE / 2.0, 0),
                        new Point(SHAPE_SIZE, SHAPE_SIZE)
                    ],
                    RenderTransform = new RotateTransform(180, SHAPE_SIZE / 2.0, SHAPE_SIZE / 2.0)
                },
                _ => throw new UnreachableException()
            };

            var color = Color.FromRgb(item.Color.R, item.Color.G, item.Color.B);
            shape.Fill = new SolidColorBrush(color);

            return shape;
        }

        private void SetUpGrid(int size)
        {
            ShapesGrid.Children.Clear();
            ShapesGrid.RowDefinitions.Clear();
            ShapesGrid.ColumnDefinitions.Clear();

            for (int i = 0; i < size; i++)
            {
                ShapesGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            }

            for (int i = 0; i < size; i++)
            {
                ShapesGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            }
        }
    }
}
