public class StaticTarget : Target
{
    public override TargetType Type => TargetType.Fixed;

    private void Reset()
    {
        points = 100;
    }
}