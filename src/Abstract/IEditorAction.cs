namespace Mallet.src.Abstract
{
    public interface IEditorAction
    {
        public string Name { get; }
        public void Redo();
        public void Undo();
        public void Clear();
    }
}
