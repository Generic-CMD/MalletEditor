using System;
using System.Data;
using System.Globalization;
using Godot;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	internal static class NumericInput
	{
		public static float ReadFloat(TreeItem editedItem, float currentValue)
		{
			string input = editedItem.GetText(1);
			if (float.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out float parsed))
				return parsed;

			if (TryCompute(input, out double result) &&
				!double.IsNaN(result) && !double.IsInfinity(result) &&
				result <= float.MaxValue && result >= -float.MaxValue)
			{
				float value = (float)result;
				editedItem.SetText(1, value.ToString("R", CultureInfo.InvariantCulture));
				return value;
			}

			editedItem.SetText(1, currentValue.ToString("R", CultureInfo.InvariantCulture));
			return currentValue;
		}

		public static int ReadInt(TreeItem editedItem, int currentValue)
		{
			string input = editedItem.GetText(1);
			if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed))
				return parsed;

			if (TryCompute(input, out double result) &&
				!double.IsNaN(result) && !double.IsInfinity(result) &&
				result >= int.MinValue && result <= int.MaxValue &&
				result == Math.Truncate(result))
			{
				int value = (int)result;
				editedItem.SetText(1, value.ToString(CultureInfo.InvariantCulture));
				return value;
			}

			editedItem.SetText(1, currentValue.ToString(CultureInfo.InvariantCulture));
			return currentValue;
		}

		private static bool TryCompute(string expression, out double result)
		{
			result = 0;
			try
			{
				object computed = new DataTable().Compute(expression, null);
				if (computed == null || computed == DBNull.Value)
					return false;

				result = Convert.ToDouble(computed, CultureInfo.InvariantCulture);
				return !double.IsNaN(result) && !double.IsInfinity(result);
			}
			catch (Exception)
			{
				return false;
			}
		}
	}
}
