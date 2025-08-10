namespace Mallet.src.Abstract
{
    public interface IEditorAction
    {
        public string Name { get; }
        public void Perform();
        public void Restore();
        public void Clear();
    }
}
