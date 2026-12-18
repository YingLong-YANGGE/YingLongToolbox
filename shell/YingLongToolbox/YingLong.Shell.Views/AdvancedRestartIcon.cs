using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;

namespace YingLong.Shell.Views;

public static class AdvancedRestartIcon
{
	private const double C = 24.0;

	private const double RingOuter = 15.8;

	private const double RingInner = 13.2;

	private const double GearOuter = 8.6;

	private const double GearRoot = 5.8;

	private const double GearHole = 2.9;

	private const int Teeth = 6;

	private const double GapFrom = -124.0;

	private const double GapTo = -52.0;

	public static Geometry? Geometry
	{
		get
		{
			try
			{
				return Build();
			}
			catch (Exception ex)
			{
				try
				{
					string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YingLongToolbox");
					Directory.CreateDirectory(text);
					File.WriteAllText(Path.Combine(text, "icon-error.txt"), ex.ToString());
				}
				catch
				{
				}
				return null;
			}
		}
	}

	private static Point P(double deg, double r)
	{
		double num = deg * Math.PI / 180.0;
		return new Point(24.0 + r * Math.Cos(num), 24.0 + r * Math.Sin(num));
	}

	private static Geometry Build()
	{
		PathFigureCollection pathFigureCollection = new PathFigureCollection();
		List<Point> list = new List<Point>();
		for (int i = 0; i <= 96; i++)
		{
			list.Add(P(-52.0 + 288.0 * (double)i / 96.0, 15.8));
		}
		for (int num = 96; num >= 0; num--)
		{
			list.Add(P(-52.0 + 288.0 * (double)num / 96.0, 13.2));
		}
		pathFigureCollection.Add(Closed(list));
		pathFigureCollection.Add(Closed(new List<Point>
		{
			P(-50.0, 11.0),
			P(-88.0, 14.5),
			P(-50.0, 18.0)
		}));
		List<Point> list2 = new List<Point>();
		double[] array = new double[7] { 0.04, 0.15, 0.29, 0.45, 0.55, 0.71, 0.85 };
		for (int j = 0; j < 6; j++)
		{
			double num2 = 22.5 + 360.0 * (double)j / 6.0;
			double num3 = 60.0;
			list2.Add(P(num2 + num3 * array[0], 5.8));
			list2.Add(P(num2 + num3 * array[1], 5.8));
			list2.Add(P(num2 + num3 * array[2], 8.6));
			list2.Add(P(num2 + num3 * array[3], 8.6));
			list2.Add(P(num2 + num3 * array[4], 8.6));
			list2.Add(P(num2 + num3 * array[5], 5.8));
			list2.Add(P(num2 + num3 * array[6], 5.8));
		}
		pathFigureCollection.Add(Closed(list2));
		List<Point> list3 = new List<Point>();
		for (int k = 0; k < 24; k++)
		{
			double num4 = -360.0 * (double)k / 24.0 * Math.PI / 180.0;
			list3.Add(new Point(24.0 + 2.9 * Math.Cos(num4), 24.0 + 2.9 * Math.Sin(num4)));
		}
		pathFigureCollection.Add(Closed(list3));
		return new PathGeometry
		{
			FillRule = FillRule.Nonzero,
			Figures = pathFigureCollection
		};
	}

	private static PathFigure Closed(IEnumerable<Point> points)
	{
		return new PathFigure
		{
			StartPoint = points.First(),
			IsClosed = true,
			IsFilled = true,
			Segments = ToSegments(points)
		};
	}

	private static PathSegmentCollection ToSegments(IEnumerable<Point> points)
	{
		PathSegmentCollection pathSegmentCollection = new PathSegmentCollection();
		foreach (Point item in points.Skip(1))
		{
			pathSegmentCollection.Add(new LineSegment
			{
				Point = item
			});
		}
		return pathSegmentCollection;
	}
}
