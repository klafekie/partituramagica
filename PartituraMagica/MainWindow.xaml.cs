#region usings

using System;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Input;
using PartituraMagica.Lib.Domain;
using ICommand = PartituraMagica.Lib.Domain.ICommand;

#endregion

namespace PartituraMagica.App
{
	/** 
   * The application main window
   */
	public partial class MainWindow : Window, IMainWindow
	{
		private readonly ICommandFactory _commandFactory;
		private readonly ICommandParameters _controller;
		private bool _initialized;
		private double _zoom = 1.0;
		private const double ZoomMin = 0.1;
		private const double ZoomMax = 8.0;

		public static RoutedUICommand AddPage { get; } = new
			RoutedUICommand("Add ...", "AddPages", typeof(MainWindow));

		public static RoutedUICommand StartPlayer { get; } = new
			RoutedUICommand("Start Player", "ShowPlayer", typeof(MainWindow),
				new InputGestureCollection
				{
					new KeyGesture(Key.Space)
				});

		public static RoutedUICommand NewPartitura { get; } = new
			RoutedUICommand("New Partitura", "NewPartitura", typeof(MainWindow),
				new InputGestureCollection
				{
					new KeyGesture(Key.N, ModifierKeys.Control)
				});


		public static RoutedUICommand RemoveBox { get; } = new
			RoutedUICommand("Remove Box", "RemoveBox", typeof(MainWindow),
				new InputGestureCollection
				{
					new KeyGesture(Key.Delete)
				});

		public static RoutedUICommand Label { get; } = new
			RoutedUICommand("Label As New Part", "LabelPart", typeof(MainWindow),
				new InputGestureCollection
				{
					new KeyGesture(Key.L, ModifierKeys.Control)
				});

		public static RoutedUICommand UnLabel { get; } = new
			RoutedUICommand("Remove Label", "UnLabelPart", typeof(MainWindow));

		public static RoutedUICommand AutoFill { get; } = new
			RoutedUICommand("Find Lines", "AutoFill", typeof(MainWindow));

		public static RoutedUICommand Exit { get; } = new
			RoutedUICommand("Exit", "CloseApplication", typeof(MainWindow));

		public static RoutedUICommand ClosePartitura { get; } = new
			RoutedUICommand("Close", "ClosePartitura", typeof(MainWindow));

		public static RoutedUICommand ShowNextPage { get; } = new
			RoutedUICommand("Next Page", "ShowNextPage", typeof(MainWindow));

		public static RoutedUICommand ShowPreviousPage { get; } = new
			RoutedUICommand("Previous Page", "ShowPreviousPage", typeof(MainWindow));

		public static RoutedUICommand TuningTone { get; } = new
			RoutedUICommand("Tuning Tone", "PlayTuningTone", typeof(MainWindow),
				new InputGestureCollection
				{
					new KeyGesture(Key.T, ModifierKeys.Control)
				});


		public MainWindow(ICommandParameters controller, ICommandFactory commandFactory)
		{
			_controller = controller;

			_commandFactory = commandFactory;

			InitializeComponent();

			_initialized = true;
			_controller.Panel = new DrawingPanel(PageCanvas);
			CurrentMouseShape = Shape.NothingSpecial;
		}

		public Shape CurrentMouseShape { get; set; }

		public float EditorZoom
		{
			get => (float)_zoom;
			set => ApplyZoom(value, null);
		}

		public Point? PreviousMousePosition { get; set; }
		public Point? CurrentMousePosition { get; set; }

		public string PartPattern
		{
			get => patternBox.Text;
			set => patternBox.Text = value;
		}

		public void ShowPartituraInfo(IEditedPartitura active)
		{
			int pageCount = active.GetPageCount();
			string star = active.Partitura.HasChanges ? "*" : "";
			Title = pageCount == 0
				? $"Partitura Magica - {Path.GetFileNameWithoutExtension(active.Path)}{star} (no pages)"
				: $"Partitura Magica - {Path.GetFileNameWithoutExtension(active.Path)}{star} ({active.CurrentPageIndex + 1} / {pageCount})";
		}

		public void ClearPartituraInfo()
		{
			Title = "Partitura Magica";
		}

		public void MessageBox(string text)
		{
			System.Windows.MessageBox.Show(text);
		}

		public bool Confirm(string message)
		{
			return System.Windows.MessageBox.Show(message, "Confirm",
				MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
		}


		public void CloseAndExit()
		{
			Application.Current.Shutdown();
		}

		public new bool IsEnabled
		{
			get => base.IsEnabled;
			set
			{
				base.IsEnabled = value;
				if (value)
					//if we don't do this, main window won't have 
					//keyboard focus after the playwindow is hidden
					Focus();
			}
		}


		private void CanExecute(object sender, CanExecuteRoutedEventArgs e)
		{
			if (!_initialized) return;
			string name = ((RoutedCommand) e.Command).Name;
			e.CanExecute = _commandFactory.Create(name).CanExecute();
		}

		private void Execute(object sender, ExecutedRoutedEventArgs e)
		{
			string name = ((RoutedCommand) e.Command).Name;
			_commandFactory.Create(name).Execute();
		}

		private void UpdateMousePosition(MouseEventArgs e)
		{
			System.Windows.Point wpfPos = e.GetPosition(PageCanvas);
			Point currentPos = new Point(wpfPos.X, wpfPos.Y);
			if (CurrentMousePosition != null && CurrentMousePosition != currentPos)
				PreviousMousePosition = CurrentMousePosition;
			CurrentMousePosition = currentPos;
		}

		private void SetMouseCursor(Shape type)
		{
			Cursor cursor;
			switch (type)
			{
				case Shape.BoxContent:
					cursor = Cursors.Hand;
					break;
				case Shape.BoxLeftTopCorner:
				case Shape.BoxRightBottomCorner:
					cursor = Cursors.SizeNWSE;
					break;
				case Shape.BoxTopMargin:
				case Shape.BoxBottomMargin:
				case Shape.BoxCenterY:
					cursor = Cursors.SizeNS;
					break;
				case Shape.BoxRightTopCorner:
				case Shape.BoxLeftBottomCorner:
					cursor = Cursors.SizeNESW;
					break;
				case Shape.BoxRightMargin:
				case Shape.BoxLeftMargin:
				case Shape.BoxSplitter:
					cursor = Cursors.SizeWE;
					break;
				case Shape.NothingSpecial:
					cursor = Cursors.Arrow;
					break;
				default:
					throw new ApplicationException("unexpected ShapeType");
			}

			Mouse.SetCursor(cursor);
		}

		private void UpdateMouseShape()
		{
			CurrentMouseShape = _controller.GetShapeAt(CurrentMousePosition.Value);
			SetMouseCursor(CurrentMouseShape);
		}

		private void PageCanvas_MouseMove(object sender, MouseEventArgs e)
		{
			UpdateMousePosition(e);
			if (e.LeftButton == MouseButtonState.Pressed && PreviousMousePosition != null)
				_commandFactory.Create("UpdateBox").TryExecute();
			else
				UpdateMouseShape();
		}

		private void PageCanvas_MouseDown(object sender, MouseButtonEventArgs e)
		{
			if (e.ClickCount == 1)
			{
				if (!_commandFactory.Create("SelectBox").TryExecute())
					_commandFactory.Create("AddBox").TryExecute();
			}
			else
			{
				UpdateMouseShape();
				if (CurrentMouseShape == Shape.BoxSplitter)
					_commandFactory.Create("RemoveSplitter").TryExecute();
				else
					_commandFactory.Create("SplitBox").TryExecute();
			}

			UpdateMouseShape();
		}

		private void PageCanvas_MouseUp(object sender, MouseButtonEventArgs e)
		{
			CurrentMouseShape = Shape.NothingSpecial;
		}

		private void ApplyZoom(double newZoom, System.Windows.Point? mouseInViewport)
		{
			newZoom = Math.Max(ZoomMin, Math.Min(ZoomMax, newZoom));
			double oldZoom = _zoom;
			_zoom = newZoom;
			PageZoom.ScaleX = _zoom;
			PageZoom.ScaleY = _zoom;

			System.Windows.Point pivot = mouseInViewport
				?? new System.Windows.Point(ScrollView.ViewportWidth / 2, ScrollView.ViewportHeight / 2);

			double pageX = (ScrollView.HorizontalOffset + pivot.X) / oldZoom;
			double pageY = (ScrollView.VerticalOffset + pivot.Y) / oldZoom;
			ScrollView.ScrollToHorizontalOffset(pageX * newZoom - pivot.X);
			ScrollView.ScrollToVerticalOffset(pageY * newZoom - pivot.Y);
		}

		private void ScrollView_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
		{
			if (Keyboard.Modifiers == ModifierKeys.Control)
			{
				System.Windows.Point mousePos = e.GetPosition(ScrollView);
				double factor = e.Delta > 0 ? 1.1 : 1.0 / 1.1;
				ApplyZoom(_zoom * factor, mousePos);
				e.Handled = true;
			}
		}

		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (Keyboard.Modifiers == ModifierKeys.Control)
			{
				if (e.Key == Key.OemPlus || e.Key == Key.Add)
				{
					ApplyZoom(_zoom * 1.25, null);
					e.Handled = true;
				}
				else if (e.Key == Key.OemMinus || e.Key == Key.Subtract)
				{
					ApplyZoom(_zoom / 1.25, null);
					e.Handled = true;
				}
				else if (e.Key == Key.D0 || e.Key == Key.NumPad0)
				{
					ApplyZoom(1.0, null);
					e.Handled = true;
				}
			}
		}

		private void WindowClosing(object sender, CancelEventArgs e)
		{
			//caution: this event is fired twice during shutdown.			
			//first when window is closed by user,
			//this leads to a call to MainWindow.CloseAndExit() which fires
			//this event again.
			ICommand cmd = _commandFactory.Create("CloseApplication");

			//Cancel closing if the piece is still open
			e.Cancel = cmd.TryExecute();
		}

		private void patternBox_LostFocus(object sender, RoutedEventArgs e)
		{
			//this.controller.Create("UpdatePartPattern").TryExecute();
		}

		private void patternBox_PreviewLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
		{
			_commandFactory.Create("UpdatePartPattern").TryExecute();
		}

		private void patternBox_PreviewKeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.Space)
			{
				if (_commandFactory.Create("UpdatePartPattern").TryExecute())
					_commandFactory.Create("ShowPlayer").TryExecute();
				e.Handled = true;
			}
		}
	}
}