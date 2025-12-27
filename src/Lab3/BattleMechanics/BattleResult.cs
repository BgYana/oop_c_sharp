namespace Itmo.ObjectOrientedProgramming.Lab3.BattleMechanics;

public abstract record BattleResult
{
    private BattleResult() { }

    public sealed record Draw : BattleResult;

    public sealed record FirstPlayerVictory : BattleResult;

    public sealed record SecondPlayerVictory : BattleResult;
}