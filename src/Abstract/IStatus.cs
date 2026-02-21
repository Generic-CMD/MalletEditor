namespace Mallet.src.Abstract
{
	public interface IStatus<T>
	{
		/// <summary>
		/// The status of the method
		/// If False the status is unsuccessful.
		/// </summary>
		public bool Status { get; }
		/// <summary>
		/// The value of the error if the status was unsuccessful.
		/// </summary>
		public T Value { get; }
	}
}
