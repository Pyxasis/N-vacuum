using System;
using System.Collections.Generic;
using System.Reflection;
using CommandSystem;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.API.Features.Pickups;
using Exiled.API.Interfaces;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using UnityEngine;

[assembly: AssemblyTitle("N-Vacuum")]
[assembly: AssemblyDescription("A vacuum tool for SCP:SL roleplay janitors")]
[assembly: AssemblyCompany("Pyxasis")]
[assembly: AssemblyProduct("N-Vacuum")]
[assembly: AssemblyVersion("1.1.0.0")]
[assembly: AssemblyFileVersion("1.1.0.0")]

namespace JanitorVacuum
{
    public sealed class Config : IConfig
    {
        public bool IsEnabled { get; set; }
        public bool Debug { get; set; }
        public float SuctionRadius { get; set; }
        public int Capacity { get; set; }
        public float CooldownSeconds { get; set; }

        public Config()
        {
            IsEnabled = true;
            Debug = false;
            SuctionRadius = 6f;
            Capacity = 24;
            CooldownSeconds = 1.25f;
        }
    }

    public sealed class Plugin : Exiled.API.Features.Plugin<Config>
    {
        internal static Plugin Instance;
        internal readonly HashSet<ushort> VacuumSerials = new HashSet<ushort>();
        internal readonly Dictionary<ushort, List<ItemType>> Contents = new Dictionary<ushort, List<ItemType>>();
        private readonly Dictionary<ushort, DateTime> cooldowns = new Dictionary<ushort, DateTime>();
        private CustomEventHandler<TogglingFlashlightEventArgs> flashlightHandler;
        private CustomEventHandler<ChangedItemEventArgs> changedItemHandler;

        public override string Name { get { return "N-Vacuum"; } }
        public override string Author { get { return "Pyxasis"; } }
        public override Version Version { get { return new Version(1, 1, 0); } }

        public override void OnEnabled()
        {
            Instance = this;
            flashlightHandler = new CustomEventHandler<TogglingFlashlightEventArgs>(OnTogglingFlashlight);
            changedItemHandler = new CustomEventHandler<ChangedItemEventArgs>(OnChangedItem);
            Exiled.Events.Handlers.Player.TogglingFlashlight += flashlightHandler;
            Exiled.Events.Handlers.Player.ChangedItem += changedItemHandler;
            base.OnEnabled();
            Log.Info("Janitor Vacuum loaded. Toggle the flashlight to vacuum the nearest ground item.");
        }

        public override void OnDisabled()
        {
            Exiled.Events.Handlers.Player.TogglingFlashlight -= flashlightHandler;
            Exiled.Events.Handlers.Player.ChangedItem -= changedItemHandler;
            VacuumSerials.Clear();
            Contents.Clear();
            cooldowns.Clear();
            Instance = null;
            base.OnDisabled();
        }

        internal Item GiveVacuum(Player player)
        {
            Item item = player.AddItem(ItemType.Flashlight);
            if (item == null)
                return null;
            VacuumSerials.Add(item.Serial);
            Contents[item.Serial] = new List<ItemType>();
            player.CurrentItem = item;
            player.ShowHint(FormatStatus(item.Serial, "JANITOR VACUUM ISSUED"), 6f);
            return item;
        }

        internal Item FindVacuum(Player player)
        {
            if (player.CurrentItem != null && VacuumSerials.Contains(player.CurrentItem.Serial))
                return player.CurrentItem;
            foreach (Item item in player.Items)
                if (VacuumSerials.Contains(item.Serial))
                    return item;
            return null;
        }

        internal int DropContents(Player player, ushort serial)
        {
            List<ItemType> stored;
            if (!Contents.TryGetValue(serial, out stored) || stored.Count == 0)
                return 0;

            int count = stored.Count;
            for (int i = 0; i < stored.Count; i++)
            {
                float angle = i * 35f * Mathf.Deg2Rad;
                float distance = 0.65f + ((i % 4) * 0.18f);
                Vector3 offset = new Vector3(Mathf.Cos(angle) * distance, 0.25f, Mathf.Sin(angle) * distance);
                Pickup.CreateAndSpawn(stored[i], player.Position + offset, Quaternion.identity, player);
            }
            stored.Clear();
            return count;
        }

        internal string FormatStatus(ushort serial, string heading)
        {
            List<ItemType> stored;
            int count = Contents.TryGetValue(serial, out stored) ? stored.Count : 0;
            return "<align=center><size=22><color=#9ed6c2><b>" + heading + "</b></color></size>\n" +
                "<size=14><color=#d9e4e0>Stored items: " + count + " / " + Config.Capacity + "</color></size>\n" +
                "<size=11><color=#8fa39c>Toggle the flashlight to vacuum one item. Use .vacdrop to empty it.</color></size></align>";
        }

        private void OnChangedItem(ChangedItemEventArgs ev)
        {
            if (ev.Item != null && VacuumSerials.Contains(ev.Item.Serial))
                ev.Player.ShowHint(FormatStatus(ev.Item.Serial, "JANITOR VACUUM"), 5f);
        }

        private void OnTogglingFlashlight(TogglingFlashlightEventArgs ev)
        {
            if (ev.Flashlight == null || !VacuumSerials.Contains(ev.Flashlight.Serial))
                return;
            ev.IsAllowed = false;

            DateTime ready;
            if (cooldowns.TryGetValue(ev.Flashlight.Serial, out ready) && ready > DateTime.UtcNow)
            {
                ev.Player.ShowHint(FormatStatus(ev.Flashlight.Serial, "VACUUM RECHARGING"), 1.2f);
                return;
            }
            cooldowns[ev.Flashlight.Serial] = DateTime.UtcNow.AddSeconds(Config.CooldownSeconds);

            List<ItemType> stored = Contents[ev.Flashlight.Serial];
            int free = Config.Capacity - stored.Count;
            if (free <= 0)
            {
                ev.Player.ShowHint(FormatStatus(ev.Flashlight.Serial, "VACUUM FULL"), 2.5f);
                return;
            }

            List<Pickup> nearby = new List<Pickup>();
            foreach (Pickup pickup in Pickup.List)
            {
                if (pickup == null || VacuumSerials.Contains(pickup.Serial))
                    continue;
                if ((pickup.Position - ev.Player.Position).sqrMagnitude <= Config.SuctionRadius * Config.SuctionRadius)
                    nearby.Add(pickup);
            }
            nearby.Sort(delegate(Pickup left, Pickup right)
            {
                float leftDistance = (left.Position - ev.Player.Position).sqrMagnitude;
                float rightDistance = (right.Position - ev.Player.Position).sqrMagnitude;
                return leftDistance.CompareTo(rightDistance);
            });

            int sucked = 0;
            if (nearby.Count > 0)
            {
                stored.Add(nearby[0].Type);
                nearby[0].Destroy();
                sucked = 1;
            }
            ev.Player.ShowHint(FormatStatus(ev.Flashlight.Serial, sucked > 0 ? "VACUUMED 1 ITEM" : "NOTHING IN RANGE"), 2.5f);
        }
    }

    [CommandHandler(typeof(ClientCommandHandler))]
    public sealed class DropVacuumCommand : ICommand
    {
        public string Command { get { return "vacdrop"; } }
        public string[] Aliases { get { return new[] { "emptyvac", "vacuumdrop" }; } }
        public string Description { get { return "Drops all items stored in your janitor vacuum."; } }

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            Plugin plugin = Plugin.Instance;
            Player player = Player.Get(sender);
            if (plugin == null || player == null) { response = "Players only."; return false; }
            Item vacuum = plugin.FindVacuum(player);
            if (vacuum == null) { response = "You do not have a Janitor Vacuum."; return false; }
            int count = plugin.DropContents(player, vacuum.Serial);
            response = count > 0 ? "Dropped " + count + " stored item(s)." : "The vacuum is empty.";
            player.ShowHint(plugin.FormatStatus(vacuum.Serial, count > 0 ? "VACUUM EMPTIED" : "VACUUM EMPTY"), 2.5f);
            return true;
        }
    }

    [CommandHandler(typeof(ClientCommandHandler))]
    public sealed class VacuumStatusCommand : ICommand
    {
        public string Command { get { return "vacstatus"; } }
        public string[] Aliases { get { return new[] { "vacuumstatus" }; } }
        public string Description { get { return "Shows the contents level of your janitor vacuum."; } }
        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            Plugin plugin = Plugin.Instance; Player player = Player.Get(sender);
            if (plugin == null || player == null) { response = "Players only."; return false; }
            Item vacuum = plugin.FindVacuum(player);
            if (vacuum == null) { response = "You do not have a Janitor Vacuum."; return false; }
            int count = plugin.Contents[vacuum.Serial].Count;
            response = "Janitor Vacuum: " + count + " / " + plugin.Config.Capacity + " items stored.";
            return true;
        }
    }

    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public sealed class VacuumAdminCommand : ICommand
    {
        public string Command { get { return "vacuum"; } }
        public string[] Aliases { get { return new[] { "janitorvacuum" }; } }
        public string Description { get { return "Gives a player a Janitor Vacuum."; } }
        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            Plugin plugin = Plugin.Instance;
            Player administrator = Player.Get(sender);
            if (plugin == null) { response = "Janitor Vacuum is unavailable."; return false; }
            if (administrator != null && (administrator.RemoteAdminPermissions & PlayerPermissions.GivingItems) == 0)
            { response = "You need the native GivingItems permission."; return false; }
            if (arguments.Array == null || arguments.Count < 2 ||
                !arguments.Array[arguments.Offset].Equals("give", StringComparison.OrdinalIgnoreCase))
            { response = "Usage: vacuum give <player id or exact name>"; return false; }
            Player target = Player.Get(arguments.Array[arguments.Offset + 1]);
            if (target == null) { response = "Target player not found."; return false; }
            if (plugin.GiveVacuum(target) == null) { response = "Could not give the vacuum."; return false; }
            response = "Gave a Janitor Vacuum to " + target.Nickname + ".";
            return true;
        }
    }
}
