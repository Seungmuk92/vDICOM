namespace vDICOM.Core.Models.Scp;

public abstract record ScpEvent(DateTime Timestamp);

public sealed record AssociationAcceptedEvent(
    DateTime Timestamp,
    string CallingAe,
    string RemoteHost,
    int RemotePort) : ScpEvent(Timestamp);

public sealed record CEchoReceivedEvent(
    DateTime Timestamp,
    string CallingAe) : ScpEvent(Timestamp);

public sealed record AssociationReleasedEvent(
    DateTime Timestamp,
    string CallingAe) : ScpEvent(Timestamp);

public sealed record AssociationAbortedEvent(
    DateTime Timestamp,
    string Reason) : ScpEvent(Timestamp);
