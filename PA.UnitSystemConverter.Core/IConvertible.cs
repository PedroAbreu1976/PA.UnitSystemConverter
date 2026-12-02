namespace PA.UnitSystemConverter.Core;

public interface IConvertible<TSelf>
{
    TSelf ToMetric();
    TSelf ToImperial();
    TSelf ToOriginal();
}

public interface IConvertibleClass<TSelf> : IConvertible<TSelf>
{

}

public interface IConvertibleRecord<TSelf> : IConvertible<TSelf>
{

}
