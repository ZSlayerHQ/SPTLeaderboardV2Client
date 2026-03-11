using Newtonsoft.Json;

namespace SPTLeaderboardV2Client.Data;

public class QuestInfoData
{
    [JsonProperty("accept_time")]
    public int AcceptTime { get; set; }

    [JsonProperty("finish_time")]
    public int FinishTime { get; set; }
}