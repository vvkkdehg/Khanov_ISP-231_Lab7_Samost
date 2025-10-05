internal class Dice
{
    private int _sides;

    public Dice(int _sides = 6)
    {
        this._sides = _sides;
    }

    public int Roll()
    {
        Random random = new Random();
        return random.Next(1, _sides + 1);
    }
}
