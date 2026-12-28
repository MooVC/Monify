namespace Monify;

using Light.GuardClauses.Exceptions;

internal static class GuardAssertions
{
    public static void Default(Action action, string parameter, string message)
    {
        Throws<ArgumentDefaultException>(action, parameter, message);
    }

    public static void Null(Action action, string parameter, string message)
    {
        Throws<ArgumentNullException>(action, parameter, message);
    }

    public static void RequiredText(Action<string> action, string parameter, string message)
    {
        Null(() => action(default!), parameter, message);
        Throws<EmptyStringException>(() => action(string.Empty), parameter, message);
        Throws<WhiteSpaceStringException>(() => action(" "), parameter, message);
    }

    private static void Throws<TException>(Action action, string parameter, string message)
        where TException : ArgumentException
    {
        TException exception = Should.Throw<TException>(action);

        exception.ParamName.ShouldBe(parameter);
        message.ShouldNotBeNullOrWhiteSpace();
        exception.Message.ShouldStartWith(message);
    }
}