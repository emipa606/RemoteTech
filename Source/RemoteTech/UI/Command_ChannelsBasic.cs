using System;
using UnityEngine;
using Verse;

namespace RemoteTech;

[StaticConstructorOnStartup]
public class Command_ChannelsBasic : Command
{
    private static readonly Texture2D[] UITex_ChannelsBasic =
    [
        ResourcesClass.Textures.rxUIChannelBasic1,
        ResourcesClass.Textures.rxUIChannelBasic2,
        ResourcesClass.Textures.rxUIChannelBasic3
    ];

    private readonly Action<int> activateCallback;
    private readonly int selectedChannel;
    protected int totalChannels = 3;

    public Command_ChannelsBasic(int selectedChannel, bool switching, Action<int> activateCallback)
    {
        this.selectedChannel = selectedChannel;
        this.activateCallback = activateCallback;
        icon = UITex_ChannelsBasic[Mathf.Clamp(selectedChannel - 1, 0, UITex_ChannelsBasic.Length - 1)];
        activateSound = ResourcesClass.Sound.rxDialClick;
        defaultDesc = "RemoteExplosive_detonatorChannelChanger_desc".Translate();
        defaultLabel = GetLabelForChannel(selectedChannel, switching);
        hotKey = ResourcesClass.KeyBinging.rxNextChannel;
    }

    public override void ProcessInput(Event ev)
    {
        base.ProcessInput(ev);
        activateCallback?.Invoke(GetNextChannel(selectedChannel));
    }

    protected static string GetLabelForChannel(int channel, bool switching)
    {
        return "RemoteExplosive_channelChanger_label".Translate(channel,
            switching ? "RemoteExplosive_channel_switching".Translate() : TaggedString.Empty);
    }

    internal int GetNextChannel(int channel)
    {
        return Mathf.Clamp((channel + 1) % (totalChannels + 1), 1, totalChannels);
    }
}