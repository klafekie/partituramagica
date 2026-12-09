#region usings

using System;
using System.Collections.Generic;
using Lamar;
using Moq;
using NUnit.Framework;
using PartituraMagica.Lib;
using PartituraMagica.Lib.Domain;
using PartituraMagica.Lib.PageEditing;
using PartituraMagica.Lib.Playing;

#endregion

namespace PartituraMagica.Test
{
	[TestFixture]
	internal class TestUtils : ICommandParameters
	{
		protected ICommandFactory Factory;
		protected Partitura Partitura;
		public FakeDrawingPanel panel;
		public Mock<IEditedPartitura> activePartitura;
		public Mock<FakeFileSystem> fileSystem;
		public Mock<IMainWindow> mainWindow;
		public Mock<ITextureCache> textureCache;
		public Mock<IApplicationConfiguration> applicationConfiguration;

		public virtual void Setup()
		{
			Partitura = new Partitura();
			panel = new FakeDrawingPanel();
			//set pagewidth and height
			Partitura.GetPage(0).PaintPage(Panel, new Point(1000, 2000),
				new AbcLabelProvider(Partitura));

			fileSystem = new Mock<FakeFileSystem> {CallBase = true};
			mainWindow = new Mock<IMainWindow>();
			textureCache = new Mock<ITextureCache>();
			applicationConfiguration = new Mock<IApplicationConfiguration>();

			var container = new Container(new TestServiceRegistry(this));
			Factory = new CommandFactory(container);
		}

		/// <summary>
		/// The size of a newly added box. A box is higher than wide, because there must be room
		/// for the centerY line (see <see cref="Box.MinDistanceY"/>).
		/// </summary>
		protected static double BoxW => Box.MinDistanceX;

		protected static double BoxH => Box.MinDistanceY;

		/// <param name="checkShape">
		/// false: do not verify that the mouse is really over a shape of the given type. Needed for moving
		/// a box of minimum height: such a box has no BoxContent area, only the centerY band.
		/// </param>
		protected void Update(Shape type, double oldX, double oldY, double newX, double newY, bool checkShape = true)
		{
			if (checkShape) AssertShapeAt(oldX, oldY, type);

			mainWindow.Setup(w => w.CurrentMousePosition).Returns(new Point(newX, newY));
			mainWindow.Setup(w => w.PreviousMousePosition).Returns(new Point(oldX, oldY));
			mainWindow.Setup(w => w.CurrentMouseShape).Returns(type);

			Factory.Create<UpdateBoxCommand>().Execute();
		}

		protected void AssertPanelContains(Rect r)
		{
			CollectionAssert.Contains(panel.Rectangles.Values, r);
		}

		protected void AssertPanelContains(Rect r, string label)
		{
			CollectionAssert.Contains(panel.Rectangles.Values, r);
			int id = -1;
			foreach (KeyValuePair<int, Rect> entry in panel.Rectangles)
				if (entry.Value == r)
				{
					id = entry.Key;
					break;
				}

			Assert.AreEqual(label, panel.Labels[id]);
		}

		protected bool CanUpdate(Shape type,
			double oldX, double oldY, double newX, double newY, bool checkShape = true)
		{
			if (checkShape) AssertShapeAt(oldX, oldY, type);
			mainWindow.Setup(w => w.CurrentMousePosition).Returns(new Point(newX, newY));
			mainWindow.Setup(w => w.PreviousMousePosition).Returns(new Point(oldX, oldY));
			mainWindow.Setup(w => w.CurrentMouseShape).Returns(type);

			return Factory.Create<UpdateBoxCommand>().CanExecute();
		}

		protected AddBoxCommand CreateAddBoxCommand(Point pos)
		{
			mainWindow.Setup(w => w.CurrentMousePosition).Returns(pos);
			return Factory.Create<AddBoxCommand>();
		}

		protected SplitBoxCommand CreateSplitBoxCommand(Point pos)
		{
			mainWindow.Setup(w => w.CurrentMousePosition).Returns(pos);
			return Factory.Create<SplitBoxCommand>();
		}

		protected RemoveSplitterCommand CreateRemoveSplitterCommand(Point pos, bool confirmResult)
		{
			mainWindow.Setup(w => w.CurrentMousePosition).Returns(pos);
			mainWindow.Setup(w => w.Confirm(It.IsAny<string>())).Returns(confirmResult);
			return Factory.Create<RemoveSplitterCommand>();
		}

		protected SelectBoxCommand CreateSelectItemCommand(Point pos)
		{
			mainWindow.Setup(w => w.CurrentMousePosition).Returns(pos);
			return Factory.Create<SelectBoxCommand>();
		}

		protected void AssertShapeAt(double x, double y, Shape type)
		{
			Assert.AreEqual(
				type,
				Active.CurrentPage.GetShapeTypeAt(new Point(x, y)));
		}

		public IDrawingPanel Panel
		{
			get => panel;
			set => throw new NotImplementedException();
		}

		public virtual IEditedPartitura Active => activePartitura.Object;

		public IFileSystem FileSystem => fileSystem.Object;


		public IMainWindow MainWindow => mainWindow.Object;
		public ITextureCache TextureCache => textureCache.Object;
		public IApplicationConfiguration ApplicationConfiguration => applicationConfiguration.Object;


		public Shape GetShapeAt(Point currentPos)
		{
			throw new NotImplementedException();
		}

		public IPlayedPartitura CreatePlayedPartitura()
		{
			throw new NotImplementedException();
		}
	}

	internal class TestServiceRegistry : ServiceRegistry
	{
		public TestServiceRegistry(TestUtils utils)
		{
			For<IMainWindow>().Use(utils.MainWindow).Singleton();
			For<ICommandParameters>().Use(utils).Singleton();
			For<IGreyImage>().Use(x => x.GetInstance<ICommandParameters>().Panel.CurrentImage);
			For<ITextureCache>().Use(utils.TextureCache).Singleton();
			For<IApplicationConfiguration>().Use(utils.ApplicationConfiguration).Singleton();
			Scan(_ =>
			{
				_.LookForRegistries();

				_.Assembly("ClassLibrary1");
				_.Assembly("Test");

				_.Include(type => type.Name.EndsWith("Command") || type.Name.EndsWith("ServiceRegistry"));
				_.AddAllTypesOf<ICommand>().NameBy(x => x.Name.Replace("Command", ""));
				//_.WithDefaultConventions(ServiceLifetime.Singleton);
			});
		}
	}
}