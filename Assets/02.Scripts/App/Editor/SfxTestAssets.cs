using System.Collections.Generic;
using Game.Common;
using UnityEditor;

namespace Game.App
{
    public sealed class SfxTestAssets
    {
        public static readonly string[] SfxIds =
        {
            "sfx_login_type",
            "sfx_login_delete",
            "sfx_login_shake",
            "sfx_login_smoke",
            "sfx_login_lid_close",
            "sfx_login_lid_open",
            "sfx_login_777",
            "sfx_login_iris",
            "sfx_scene_open",
            "sfx_rarity_uncommon",
            "sfx_rarity_rare",
            "sfx_genesis_rain",
            "sfx_rank_up",
            "sfx_firework_launch",
            "sfx_firework_burst",
            "sfx_item_swap",
            "sfx_codex_new",
            "sfx_hatch",
            "sfx_hatch_drop",
            "sfx_tub_lid_close",
            "sfx_tub_lid_open",
            "sfx_tub_swing",
            "sfx_tub_land",
            "sfx_explosive_burst",
            "sfx_quantity_rattle",
            "sfx_slot_lever",
            "sfx_slot_tick",
            "sfx_slot_stop",
            "sfx_wheel_win",
            "sfx_slot_jackpot",
            "sfx_wheel_light_up",
            "sfx_bonus_hit",
            "sfx_score_rise",
        };

        private const string SfxFolder = "Assets/06.Audio/Sfx/";
        private const string AssetExtension = ".asset";

        private readonly Dictionary<string, SfxData> _sfxById = new Dictionary<string, SfxData>();
        private SfxSyncTimings _syncTimings;

        public SfxSyncTimings SyncTimings
        {
            get
            {
                if (_syncTimings == null)
                {
                    _syncTimings = AssetDatabase.LoadAssetAtPath<SfxSyncTimings>(SfxFolder + "sfx_sync_timings" + AssetExtension);
                }

                return _syncTimings;
            }
        }

        public SfxData FindSfx(string sfxId)
        {
            if (!_sfxById.TryGetValue(sfxId, out SfxData sfx) || sfx == null)
            {
                sfx = AssetDatabase.LoadAssetAtPath<SfxData>(SfxFolder + sfxId + AssetExtension);
                _sfxById[sfxId] = sfx;
            }

            return sfx;
        }
    }
}
