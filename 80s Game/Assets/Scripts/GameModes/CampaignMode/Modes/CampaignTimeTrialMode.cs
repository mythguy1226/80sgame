/// <summary>
/// Time trial mode
/// Game mode exclusive to the campaign
/// </summary>
public class CampaignTimeTrialMode : AbsGameMode
{
    public CampaignTimeTrialMode(TargetManager man) : base(man)
    {
    }
    public override void OnTargetReset()
    {
        throw new System.NotImplementedException();
    }

    protected override void CallNextRound()
    {
        throw new System.NotImplementedException();
    }

    protected override void EndGame()
    {
        throw new System.NotImplementedException();
    }

    protected override int GetNextAvailableBat()
    {
        throw new System.NotImplementedException();
    }

    protected override void SetupAllowedData()
    {
        throw new System.NotImplementedException();
    }

    protected override void StartNextRound(bool isFirstRound = false)
    {
        throw new System.NotImplementedException();
    }

    protected override void UpdateRoundParams()
    {
        throw new System.NotImplementedException();
    }
}