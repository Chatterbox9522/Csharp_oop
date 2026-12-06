class Box<T>
{
    private T item;

    public void Put(T item)
    {
        this.item = item;
    }

    public T Get()
    {
        return item;
    }
}
