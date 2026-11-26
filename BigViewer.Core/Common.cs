using System.IO.Compression;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace BigViewer.Core
{
    public static class Common
    {
        public static string GetTypeName(uint type)
        {
            return type switch
            {
                Constants.resourceTypeData => "data",
                Constants.resourceTypeString => "string",
                Constants.resourceTypePng => "png",
                Constants.resourceTypeWav => "wav",
                Constants.resourceTypeKeyset => "keyset",
                Constants.resourceTypeAgg => "agg",
                _ => type.ToString("X8"),
            };
        }

        public static string GetFormatName(uint format)
        {
            return format switch
            {
                1 => "none",
                2 => "zlib",
                _ => "unknown",
            };
        }

        public static string GetDictKeyName(uint dictKey)
        {
            return dictKey switch
            {
                Constants.dictKeyInitData => "___INIT_DATA",
                Constants.dictKeyGameTocKeyset => "___GAME_TOC_KEYSET",
                Constants.dictKeyObjectScriptCounts => "OBJECT_SCRIPT__COUNTS_",
                Constants.dictKeySpriteGluArchetypeCount => "SPRITEGLU__ARCHETYPE_COUNT",
                Constants.dictKeySpriteGluBinaryArchetype000 => "SPRITEGLU__BINARY_ARCHETYPE_000",
                Constants.dictKeySpriteGluBinaryGlobal => "SPRITEGLU__BINARY_GLOBAL",
                Constants.dictKeySpriteGluPackCount => "SPRITEGLU__PACK_COUNT",
                Constants.dictKeySpriteGluSpriteCount => "SPRITEGLU__SPRITE_COUNT",
                Constants.dictKeySpriteGluSpriteMapCount => "SPRITEGLU__SPRITEMAP_COUNT",
                Constants.dictKeyTextureMapGlobal => "TEXTURE_MAP_GLOBAL",
                0xDA6FEB83u => "KEYSET_SPLASH_IMAGES",
                0x80DBB06Cu => "KEYSET_SPLASH_TEXT",
                0x357AD3BDu => "KEYSET_SPLASH_TEXT_ANDROID",
                0x1BF035BFu => "FONT_KEYSET",
                Constants.dictKeyBaseTextureMap => "BASE_TEXTURE_MAP",
                Constants.dictKeyBaseTexturePage0 => "BASE_TEXTURE_PAGE_0",
                0xB2DEE351u => "BIN_DATA_APPPROPERTIES",
                0xAC3B9A5Cu => "GLU_MOVIE__SOUNDS_",
                0xC942DC3Du => "GLU_MOVIE_ACHIEVEMENT_OVERLAY",
                0xAEB4EB3Fu => "GLU_MOVIE_ADD_FRIENDS_POPUP",
                0x3A0922C7u => "GLU_MOVIE_ADD_FRIENDS_POPUP_SMALL",
                0x48B33650u => "GLU_MOVIE_BACK_BUTTON",
                0x206DE9DAu => "GLU_MOVIE_BG_OPTIONS",
                0x63146C82u => "GLU_MOVIE_BRO_BUFFS_DETAILS",
                0x69309878u => "GLU_MOVIE_BRO_GIFTS_OVERLAY",
                0x319884D5u => "GLU_MOVIE_BRO_OP_BOX",
                0x9A8B7D33u => "GLU_MOVIE_BRO_OP_METER",
                0xD36211A2u => "GLU_MOVIE_BRO_OP_METER_BLUE",
                0x97D344C6u => "GLU_MOVIE_BRO_OPS_DETAILS",
                0x9DF3711Cu => "GLU_MOVIE_BRO_OPS_OVERLAY",
                0x71592B5Bu => "GLU_MOVIE_BRO_OPS_OVERLAY_BOX",
                0x75A52D1Fu => "GLU_MOVIE_BRO_OPS_OVERLAY_INTERSITIAL",
                0x93A95CA4u => "GLU_MOVIE_BRO_OPS_OVERLAY_SCROLL",
                0xD2E0917Au => "GLU_MOVIE_BROBUFF_BOX",
                0x2D09EC98u => "GLU_MOVIE_BROBUFF_MENU",
                0xAFC4917Bu => "GLU_MOVIE_BROTHER_BOX",
                0x917E1EA0u => "GLU_MOVIE_BROTHER_BOX_END",
                0xA532F544u => "GLU_MOVIE_BROTHER_MENU_SCROLL",
                0x038A59A8u => "GLU_MOVIE_BROTHER_MENU_SCROLL_3_OPTION",
                0x481D0E95u => "GLU_MOVIE_BROTHER_REWARD",
                0x48760974u => "GLU_MOVIE_BROTHER_TOGGLE",
                0xF857BEEDu => "GLU_MOVIE_BUCKET_BUTTON",
                0x53D80A22u => "GLU_MOVIE_BUCKET_FILL",
                0xB8A818A0u => "GLU_MOVIE_BUTTON_LG",
                0x8A868B6Fu => "GLU_MOVIE_BUTTON_MED",
                0x6A2C5B5Fu => "GLU_MOVIE_BUTTON_MED_RIGHT",
                0x8495EE06u => "GLU_MOVIE_BUTTON_SMALL",
                0xB8A819EBu => "GLU_MOVIE_BUTTON_XL",
                0x9D5C5D4Du => "GLU_MOVIE_CHAMBER_OVERLAY",
                0x8E6C5312u => "GLU_MOVIE_DEATHMATCH_GUN_CARD",
                0xE5D5FD7Bu => "GLU_MOVIE_DEATHMATCH_GUN_SLOTS",
                0x3D511BEBu => "GLU_MOVIE_DEATHMATCH_ONLY_POWERUPS",
                0x73E32901u => "GLU_MOVIE_ENLIST_OFFLINE_BUTTON",
                0x8E96A3D2u => "GLU_MOVIE_EXPLOD_POPUP",
                0x6D28AF3Du => "GLU_MOVIE_EXPLODIUM",
                0x8FF38DB5u => "GLU_MOVIE_EXPLODIUM_BG",
                0xF38D053Fu => "GLU_MOVIE_EXPLODIUM_ICON",
                0xF39284A3u => "GLU_MOVIE_GAMYSPY_FRIENDS_LIST",
                0x66FF43C6u => "GLU_MOVIE_GAMYSPY_FRIENDS_LIST_SCROLL",
                0xBF9B52BBu => "GLU_MOVIE_GAMYSPY_LOGIN",
                0xF8744607u => "GLU_MOVIE_GAMYSPY_POPUPS",
                0x395D90DFu => "GLU_MOVIE_GRENADE_BUTTON",
                0x21B9E82Eu => "GLU_MOVIE_GUN_LAYOUT",
                0x32CACA3Bu => "GLU_MOVIE_HEADER",
                0x2DA807D7u => "GLU_MOVIE_HUD_PAD",
                0xBEF7CCB0u => "GLU_MOVIE_HUD_PAD_BARSONLY",
                0x7A291ED4u => "GLU_MOVIE_HUD_PAD_IPAD",
                0xA807E358u => "GLU_MOVIE_HUD_PAUSE",
                0x39C9EE5Fu => "GLU_MOVIE_HUD_PAUSE_XPLODIUMONLY",
                0xD74F26F0u => "GLU_MOVIE_INCENTIVES_POPUP",
                0x88A2B1B2u => "GLU_MOVIE_INFO_CLUSTER",
                0x8BBBA132u => "GLU_MOVIE_LEVEL_UP",
                0x7FB8329Du => "GLU_MOVIE_LIST_MENU",
                0x8C8B9A97u => "GLU_MOVIE_LIST_MENU_BUTTON",
                0x98DBF8E7u => "GLU_MOVIE_LIST_MENU_PAUSE",
                0x298DFB5Cu => "GLU_MOVIE_LIST_MENU_TEXT",
                0x9F8CBDA3u => "GLU_MOVIE_LOTTERY_POPUP",
                0x8CBDA6BDu => "GLU_MOVIE_LOTTERY_POPUP_2",
                0x1B1B0D0Eu => "GLU_MOVIE_MAP_PARALAX_COPY",
                0x05C3FE79u => "GLU_MOVIE_MAP_RETICLE",
                0x29FFA3FAu => "GLU_MOVIE_MASTERY",
                0xDE789FD7u => "GLU_MOVIE_MISSION_BOX",
                0xDE7898DBu => "GLU_MOVIE_MISSION_END",
                0xE4891B99u => "GLU_MOVIE_MISSION_LIST",
                0xE4890648u => "GLU_MOVIE_MISSION_MENU",
                0x1C8E4B22u => "GLU_MOVIE_MISSION_OBJECTIVES",
                0x4B27AA1Au => "GLU_MOVIE_MISSION_OBJECTIVES_BOX",
                0x9C65C705u => "GLU_MOVIE_MODEL_GALLERY_ITEM",
                0xEF072450u => "GLU_MOVIE_MOVE_STICK_INTRO",
                Constants.dictKeyGluMovieMovie => "GLU_MOVIE_MOVIE",
                0x0795153Au => "GLU_MOVIE_MULTIPLAYER_AND_VERSUS_MAP",
                0x65A7160Bu => "GLU_MOVIE_MULTIPLAYER_MAP",
                0x2385D46Eu => "GLU_MOVIE_NETWORK_CONNECTION",
                0x9CF0E517u => "GLU_MOVIE_OFFLINE_BROHOOD",
                0xFF8D0733u => "GLU_MOVIE_ON_DUTY_STAMP",
                0xEC4D183Du => "GLU_MOVIE_PANIC_TOUCH_EFFECT",
                0x29297FDDu => "GLU_MOVIE_PERFECT_WAVE",
                0x03D81C6Bu => "GLU_MOVIE_PLANET_FLAG",
                0x03D8B5A8u => "GLU_MOVIE_PLANET_MULT",
                0x9945BC17u => "GLU_MOVIE_PLAYER_SELECT",
                0x3341C039u => "GLU_MOVIE_POP_UP",
                0x63341CA2u => "GLU_MOVIE_POPUP",
                0x64451BB2u => "GLU_MOVIE_POPUP_BRANCH",
                0x6F9E7EA7u => "GLU_MOVIE_POWER_UP_LAYOUT",
                0x6831BAFFu => "GLU_MOVIE_POWERUP_BUTTON",
                0xD01AF96Fu => "GLU_MOVIE_POWERUP_MENU_NEW",
                0xC6A67BF6u => "GLU_MOVIE_POWERUP_MENU_NEW_COPY",
                0x845C29D3u => "GLU_MOVIE_PROMPT_BUTTONS",
                0x790BEA72u => "GLU_MOVIE_RADIAL_WIDGET",
                0xE81A1E88u => "GLU_MOVIE_REMATCH_BUTTON",
                0x8DD48351u => "GLU_MOVIE_REMATCH_BUTTON_DISABLED",
                0x7063BD4Fu => "GLU_MOVIE_SCROLLBAR_HORIZ",
                0xE7CD27FCu => "GLU_MOVIE_SCROLLBAR_SMALL_VERT",
                0x5707D1CDu => "GLU_MOVIE_SCROLLBAR_VERT",
                0x0CBF3455u => "GLU_MOVIE_SHOOT_STICK_INTRO",
                0x773F8D9Bu => "GLU_MOVIE_SHOP_BOX",
                0x71EB8D71u => "GLU_MOVIE_SORT_BAR",
                0x336F1E41u => "GLU_MOVIE_SPLASH",
                0xEDE74F58u => "GLU_MOVIE_SPLASH_INTRO_MP",
                0x3C36A2DEu => "GLU_MOVIE_STORE_MENU",
                0x354500B0u => "GLU_MOVIE_STORE_SCROLL",
                0x5430C3BEu => "GLU_MOVIE_TRUNK_BUTTONS",
                0x817A5938u => "GLU_MOVIE_TUT_ARROWS",
                0xE3945EC6u => "GLU_MOVIE_UPGRADE_POPUP",
                0x88B279AEu => "GLU_MOVIE_WAVE_CLEARED",
                0xA9B2B29Fu => "GLU_MOVIE_WAVE_SELECT",
                0xA1E23B97u => "GLU_MOVIE_WAVE_SELECT_BUTTON",
                0xA9E576FBu => "GLU_MOVIE_WAVE_WRAPUP",
                0x59389E6Du => "GLU_MOVIE_WEAPON_TOGGLE",
                0x2A3EBBCBu => "GLU_MOVIE_WEAPON_UPGRADE_MASTERY",
                0xD85389A6u => "GLU_MOVIE_WELCOME_NEW",
                0x273337DFu => "GLU_MOVIE_WIPE",
                0xDF388585u => "GLU_MOVIE_WRAPUP_BOX",
                0x80755F4Du => "GLU_MOVIE_WRAPUP_GALLERY",
                0xD546E1BAu => "GLU_MOVIE_WRAPUP_MENU_SCROLL",
                0xB944BCEDu => "GLU_MOVIE_WRAPUP_SCREEN",
                0x4BCE8D14u => "GLU_MOVIE_WRAPUP_SCREEN_MP",
                0xB501600Du => "IDB_AVATAR_DEFAULT1",
                0xB501600Eu => "IDB_AVATAR_DEFAULT2",
                0x07B3906Au => "IDB_GLU_G",
                0x07B39061u => "IDB_GLU_L",
                0x07B39078u => "IDB_GLU_U",
                0xFADC3396u => "IDB_SPLASH_MAIN",
                0xA648BAB7u => "IDB_SPLASH0",
                0xC11221F4u => "IDB_SWERVENET_ALERT_BORDER",
                0x64727EE5u => "IDB_SWERVENET_ALERT_BORDER_PRESSED",
                0xFDB11062u => "IDB_SWERVENET_ALERT_CLOSE_BUTTON",
                0x58D1777Bu => "IDB_SWERVENET_ALERT_CLOSE_BUTTON_PRESSED",
                0x6DFF971Au => "IDS_ABOUT_TEXT_FORMATTED",
                0x87144EB5u => "IDS_ABOUT_TEXT_PLAIN",
                0xBCB675EFu => "IDS_ABOUT_TITLE",
                0x6B577E85u => "IDS_ACCEPT",
                0x3FAC02C0u => "IDS_ACCOUNT_CHANGE_DESC",
                0xFAD0EBB9u => "IDS_ACCOUNT_CHANGE_TITLE",
                0x119CC147u => "IDS_ACCOUNT_CONFLICT_DESC0",
                0x119CC146u => "IDS_ACCOUNT_CONFLICT_DESC1",
                0x119CC145u => "IDS_ACCOUNT_CONFLICT_DESC2",
                0x118C06C2u => "IDS_ACCOUNT_CONFLICT_TITLE",
                0x6663CBB4u => "IDS_ACCOUNT_LOGOUT_CONF_DESC",
                0x663C7CF3u => "IDS_ACCOUNT_LOGOUT_CONF_TITLE",
                0x3CBC0DB6u => "IDS_ACCOUNT_LOGOUT_DESC",
                0xCBD01CD9u => "IDS_ACCOUNT_LOGOUT_TITLE",
                0x672D1F13u => "IDS_ACCOUNT_RECONNECT_DESC",
                0x72C12683u => "IDS_ACCOUNT_RECONNECT_TITLE",
                0x77B9CF48u => "IDS_ADCOLONY_NOT_READY_CAPTION",
                0xC2F67C8Bu => "IDS_ADCOLONY_NOT_READY_MSG",
                0x90302EBBu => "IDS_ADCOLONY_WATCH_VIDEO_CAPTION",
                0x23399F02u => "IDS_ADCOLONY_WATCH_VIDEO_MSG",
                0x6DC656A6u => "IDS_ANDROID_UI_ADD_BUDDY",
                0x6CC806C6u => "IDS_ANDROID_UI_AUTOMATCH",
                0x6B036008u => "IDS_ANDROID_UI_CANCEL",
                0xB47BFCE3u => "IDS_ANDROID_UI_DECLINE",
                0x501DC1EEu => "IDS_ANDROID_UI_FRIENDS_TITLE",
                0xC7146B09u => "IDS_ANDROID_UI_GO",
                0x6BADEB11u => "IDS_ANDROID_UI_INVITE",
                0x1A79284Eu => "IDS_ANDROID_UI_LOGIN_CREATE_ACCOUNT",
                0xAAF72503u => "IDS_ANDROID_UI_LOGIN_EMAIL",
                0xFE0504A5u => "IDS_ANDROID_UI_LOGIN_LOGINTO",
                0xFAAFCEA8u => "IDS_ANDROID_UI_LOGIN_NAME",
                0xFAAE3D09u => "IDS_ANDROID_UI_LOGIN_PSWD",
                0xAAE6705Au => "IDS_ANDROID_UI_LOGIN_TITLE",
                0xC7146B8Du => "IDS_ANDROID_UI_OK",
                0x34DDE744u => "IDS_ANDROID_UI_REMOVE_BUDDY",
                0x46A06D08u => "IDS_ANDROID_UI_RETRY",
                0x6A07816Cu => "IDS_ANDROID_UI_SEARCH",
                0x6A17AED0u => "IDS_ANDROID_UI_SUBMIT",
                0x2AB8AD6Du => "IDS_APPSTORE_GAME_EMAIL_URL",
                0x1739C141u => "IDS_APPSTORE_GAME_SMS_URL",
                0x307D10D2u => "IDS_APPSTORE_RATE_URL",
                0xD690C828u => "IDS_BETA_COMING_SOON_BODY",
                0x691AF098u => "IDS_BETA_COMING_SOON_TITLE",
                0x0720FA78u => "IDS_BRO_AUTOSEL_BODY",
                0xA170B117u => "IDS_BRO_SELECT_BODY",
                0x171A606Fu => "IDS_BRO_SELECT_TITLE",
                0x9157001Bu => "IDS_BROTHER_AUTOSELECT_ASK",
                0x15703D10u => "IDS_BROTHER_AUTOSELECT_BODY",
                0x91570F46u => "IDS_BROTHER_AUTOSELECT_OFF",
                0x091570C8u => "IDS_BROTHER_AUTOSELECT_ON",
                0x5712A014u => "IDS_BROTHER_AUTOSELECT_TITLE",
                0x713D3A90u => "IDS_BROTHER_AUTOSELECT_TOGGLE",
                0x6B75A9CDu => "IDS_CANCEL",
                0xDAFE23B3u => "IDS_CHALLENGE_PUSH_TOGGLE_OFF_GAME",
                0x6D3764C7u => "IDS_CHALLENGE_PUSH_TOGGLE_ON_GAME",
                0x10DBDD52u => "IDS_CHALLENGES_CATEGORY1",
                0x10DBDD51u => "IDS_CHALLENGES_CATEGORY2",
                0x10DBDD50u => "IDS_CHALLENGES_CATEGORY3",
                0x87AFF57Fu => "IDS_CHALLENGES_DESC",
                0xC36D8350u => "IDS_CHALLENGES_ENLIST_DESC_FACEBOOK",
                0xAF4E2082u => "IDS_CHALLENGES_INVITE",
                0x08708A56u => "IDS_CHALLENGES_INVITE_SENT",
                0x1B81B16Au => "IDS_CHALLENGES_NOTIF_COMPLETION",
                0x296A0D0Cu => "IDS_CHALLENGES_NOTIF_FRIEND_COMPLETION",
                0x1A9E9EC4u => "IDS_CHALLENGES_NOTIF_FRIEND_REQUEST",
                0xFF021E95u => "IDS_CHALLENGES_OFFLINE_DESC_FACEBOOK",
                0xC8FC6674u => "IDS_CHALLENGES_PROGRESS_KILLS",
                0x6116B8CCu => "IDS_CHALLENGES_PROMPT_COMPLETE_DESC1",
                0x6116B8CFu => "IDS_CHALLENGES_PROMPT_COMPLETE_DESC2",
                0x6116B8CEu => "IDS_CHALLENGES_PROMPT_COMPLETE_DESC3",
                0x61067F48u => "IDS_CHALLENGES_PROMPT_COMPLETE_TITLE",
                0x713D0ED3u => "IDS_CHALLENGES_PUSH_NOTIF",
                0xEC54D81Eu => "IDS_CHALLENGES_REQUEST",
                0xFF65816Cu => "IDS_CHALLENGES_REQUEST_ANONYMOUS",
                0x2EC901B0u => "IDS_CHALLENGES_REQUEST_COMPLETE",
                0x54D81BE3u => "IDS_CHALLENGES_REQUESTS1",
                0x54D81BE0u => "IDS_CHALLENGES_REQUESTS2",
                0xEDB9860Du => "IDS_CHALLENGES_REWARD_COLLECTED",
                0x8E609BDCu => "IDS_CHALLENGES_REWARD_SOLO",
                0xD89B542Du => "IDS_CHALLENGES_REWARD_TIER_COMPLETED",
                0xE60EC529u => "IDS_CHALLENGES_REWARD_TIER1",
                0xE60EC52Au => "IDS_CHALLENGES_REWARD_TIER2",
                0x3D47405Bu => "IDS_CHALLENGES_SIDEBAR_TITLE",
                0x7AE8904Du => "IDS_CHALLENGES_TITLE",
                0x875FAFDDu => "IDS_CONVERT_SOFT_TO_HARD_FAIL_BODY",
                0x75EC9CCDu => "IDS_CONVERT_SOFT_TO_HARD_FAIL_TITLE",
                0xC6D07DF0u => "IDS_COPYRIGHT_TEXT_FORMATTED",
                0x6DF2E59Eu => "IDS_COPYRIGHT_TEXT_PLAIN",
                0xB0C76175u => "IDS_DISMISS",
                0x13ABA61Fu => "IDS_DOCKED_STICKS_BODY",
                0x7F3D2A3Eu => "IDS_DOCKED_STICKS_OFF_GAME",
                0xB76B545Fu => "IDS_DOCKED_STICKS_ON_GAME",
                0xCC867DA9u => "IDS_EXIT_BODY",
                0x89CB74D4u => "IDS_EXIT_PROMPT_TEXT",
                0x9CA7808Du => "IDS_EXIT_PROMPT_TITLE",
                0xCB71AB89u => "IDS_EXIT_TITLE",
                0x4ABC7178u => "IDS_EXPERIENCE",
                0xD59DD464u => "IDS_FACEBOOK_LOGIN",
                0x161632C4u => "IDS_FACEBOOK_LOGIN_BODY",
                0x59DD51A9u => "IDS_FACEBOOK_LOGOUT",
                0x07AD25E5u => "IDS_FRIEND_ACTIVE_TITLE",
                0xF5D01CA1u => "IDS_FRIEND_BUFFS_TITLE",
                0x76D2D77Du => "IDS_FRIEND_CATEGORY1",
                0x76D2D77Eu => "IDS_FRIEND_CATEGORY2",
                0x76D2D77Fu => "IDS_FRIEND_CATEGORY3",
                0xB5D1B6B5u => "IDS_FRIEND_DAILYBONUS",
                0x6B01550Fu => "IDS_FRIEND_DAILYBONUS_USED",
                0x3E16C489u => "IDS_FRIEND_DEFAULT_BRO1",
                0x3E16C48Au => "IDS_FRIEND_DEFAULT_BRO2",
                0xE3CCC530u => "IDS_FRIEND_ENLIST_DESC_FACEBOOK",
                0x70D334D9u => "IDS_FRIEND_LEVEL",
                0xF0DAD007u => "IDS_FRIEND_LIST_NEXT",
                0xF0DB26D5u => "IDS_FRIEND_LIST_PREV",
                0xD0144AD5u => "IDS_FRIEND_OFFLINE",
                0xF51178A8u => "IDS_FRIEND_OFFLINE_DESC_FACEBOOK",
                0x5C4A635Eu => "IDS_FRIEND_POWER_ARMOUR",
                0x09787B91u => "IDS_FRIEND_POWER_DAILY_BONUS",
                0x5C096C69u => "IDS_FRIEND_POWER_DAMAGE",
                0xA5CFACC4u => "IDS_FRIEND_POWER_DROP_RATE",
                0xB9318674u => "IDS_FRIEND_POWER_EXPERIENCE",
                0x95A4BFE5u => "IDS_FRIEND_POWER_FRIEND_COUNT_PLURAL",
                0x95901A3Cu => "IDS_FRIEND_POWER_FRIEND_COUNT_SINGLE",
                0x1D7D5AF1u => "IDS_FRIEND_POWER_REFINERY_OUTPUT",
                0xC4D68E81u => "IDS_FRIEND_POWER_SPEED",
                0xD87250A0u => "IDS_FRIEND_POWER_XPLODIUM",
                0x506DF14Fu => "IDS_FRIEND_RESERVE_TITLE",
                0x70CD37BCu => "IDS_FRIEND_RETRY",
                0x6D870C63u => "IDS_FRIEND_XP",
                0xCC99169Cu => "IDS_GREETING_BRO1",
                0xCC99169Fu => "IDS_GREETING_BRO2",
                0xF38F77F5u => "IDS_GREETING_OFFLINE_BROTHERHOOD_FACEBOOK",
                0xFC02710Bu => "IDS_GREETING_OFFLINE_CHALLENGES_FACEBOOK",
                0x693DECD4u => "IDS_GREETING_OFFLINE_TITLE",
                0xCC99C55Cu => "IDS_GREETING_OPS1",
                0xCC99C55Fu => "IDS_GREETING_OPS2",
                0x986C75ADu => "IDS_GREETING_TITLE1",
                0x986C75AEu => "IDS_GREETING_TITLE2",
                0x986C75AFu => "IDS_GREETING_TITLE3",
                0xE87A12B0u => "IDS_GWALLET_WELCOME_DESC",
                0x87B1ECABu => "IDS_GWALLET_WELCOME_TITLE",
                0x19C67DA5u => "IDS_HELP_BODY",
                0x75C6ACD3u => "IDS_HELP_BRO_BUFFS_BODY_FACEBOOK",
                0x50A1B61Eu => "IDS_HELP_BRO_BUFFS_TITLE",
                0xBD2D0B0Eu => "IDS_HELP_BRO_OPS_BODY",
                0xD1C6C1FEu => "IDS_HELP_BRO_OPS_TITLE",
                0x1BA1DA7Au => "IDS_HELP_BROHOOD_BODY_FACEBOOK",
                0x36C6C08Fu => "IDS_HELP_BROHOOD_TITLE",
                0x3E0DBBCEu => "IDS_HELP_CONTROLS_BODY",
                0xBBCB976Du => "IDS_HELP_CONTROLS_BODY_PSP",
                0xF0CDCDF6u => "IDS_HELP_CONTROLS_TITLE",
                0xC6B4AC41u => "IDS_HELP_EXPERIENCE_BODY",
                0x6B5CB519u => "IDS_HELP_EXPERIENCE_TITLE",
                0xE67346D8u => "IDS_HELP_MASTERED_BODY",
                0x77221C9Bu => "IDS_HELP_MASTERED_TITLE",
                0x78644FA1u => "IDS_HELP_MULTIPLAYER_ANDROID",
                0x756D03A1u => "IDS_HELP_MULTIPLAYER_TITLE",
                0x0E5C3DC7u => "IDS_HELP_PERFECT_BODY",
                0xE6D5AD65u => "IDS_HELP_PERFECT_TITLE",
                0x9D00ADE1u => "IDS_HELP_REFINE_BODY_FACEBOOK",
                0xB8E7B714u => "IDS_HELP_REFINE_TITLE",
                0x1A134C6Fu => "IDS_HELP_STORE_BODY",
                0x0C6ABF73u => "IDS_HELP_STORE_BODY_PSP",
                0xA125B7E4u => "IDS_HELP_STORE_TITLE",
                0xD46E1C64u => "IDS_HELP_STREAK_BODY",
                0x46E7B758u => "IDS_HELP_STREAK_TITLE",
                0x0FC5CBFDu => "IDS_HELP_TIPSTRICKS_BODY",
                0xFC4ACED5u => "IDS_HELP_TIPSTRICKS_TITLE",
                0x9F71AB44u => "IDS_HELP_TITLE",
                0x46F74868u => "IDS_HELP_XPLODIUM_BODY",
                0x7F62F791u => "IDS_HELP_XPLODIUM_TITLE",
                0xB1B3A098u => "IDS_HOW_TO_GET_BROS_BODY",
                0x1B2C788Eu => "IDS_HOW_TO_GET_BROS_TITLE",
                0xAB075666u => "IDS_HUD_BOSS_WAVE_CLEAR",
                0xAB16D350u => "IDS_HUD_BOSS_WAVE_START",
                0xA73754A1u => "IDS_HUD_CHALLENGE_UPDATE",
                0x7F00BD25u => "IDS_HUD_DEATH_MATCH_DEATH",
                0xD7F0F71Fu => "IDS_HUD_DEATH_MATCH_KILL",
                0xF16AD6A6u => "IDS_HUD_DEATH_MATCH_START1",
                0xF16AD6A5u => "IDS_HUD_DEATH_MATCH_START2",
                0xE9DC17D9u => "IDS_HUD_DEATH_MATCH_USE_POWERUP",
                0x11D02B02u => "IDS_HUD_DEATHS",
                0x1A0E5E46u => "IDS_HUD_ENEMY_DAMAGE",
                0x1ACA927Bu => "IDS_HUD_ENEMY_HEALTH",
                0xC10AC8BBu => "IDS_HUD_EXPERIENCE_UP",
                0x032DCAE1u => "IDS_HUD_HEALTH_UP",
                0xBDA740F2u => "IDS_HUD_HORDE_CLEAR",
                0xBDB6C5C4u => "IDS_HUD_HORDE_START",
                0x2771A395u => "IDS_HUD_KILL_STREAK",
                0x1122CE2Eu => "IDS_HUD_KILLS",
                0xB6B068B0u => "IDS_HUD_LEVEL_REACHED",
                0x514A4B0Fu => "IDS_HUD_LEVEL_UP",
                0xAB0C7AF9u => "IDS_HUD_POINTS_UP",
                0x150A91B9u => "IDS_HUD_REV_CLEAR",
                0x113A6CD8u => "IDS_HUD_SCORE",
                0x4B668DA7u => "IDS_HUD_WAVE_CLEAR",
                0x750CC42Fu => "IDS_HUD_WAVE_PERFECT",
                0xD31D5053u => "IDS_HUD_WAVE_PERFECT_SUMMARY",
                0x4B770891u => "IDS_HUD_WAVE_START",
                0x0A62F0BFu => "IDS_HUD_WEAPON_MASTERED",
                0xC564CFFCu => "IDS_IAP_PLEASE_WAIT_BODY",
                0x565A8EC9u => "IDS_IAP_PLEASE_WAIT_TITLE",
                0xD11AF817u => "IDS_INCENTIVE_COMMON",
                0x14AEFBCEu => "IDS_INCENTIVE_INSTALL_ANON1",
                0x14AEFBCDu => "IDS_INCENTIVE_INSTALL_ANON2",
                0xF14ADF18u => "IDS_INCENTIVE_INSTALL_BODY",
                0x14A1097Eu => "IDS_INCENTIVE_INSTALL_NAME1",
                0x14A1097Du => "IDS_INCENTIVE_INSTALL_NAME2",
                0xA9641F9Cu => "IDS_INCENTIVE_INVITE_ANON1",
                0xA9641F9Fu => "IDS_INCENTIVE_INVITE_ANON2",
                0xDA96706Du => "IDS_INCENTIVE_INVITE_BODY",
                0xA96BED2Cu => "IDS_INCENTIVE_INVITE_NAME1",
                0xA96BED2Fu => "IDS_INCENTIVE_INVITE_NAME2",
                0xA9D00304u => "IDS_INCENTIVE_RARE",
                0x9D06A69Fu => "IDS_INCENTIVE_TITLE",
                0xB8B5F0B1u => "IDS_LOADING",
                0x3A7A7B2Eu => "IDS_LOCAL_NOTIFICATION_CHAMBER_ALERT",
                0xA3A7E4ACu => "IDS_LOCAL_NOTIFICATION_CHAMBER_BODY",
                0x065E63AEu => "IDS_LOCAL_NOTIFICATION_DAILY_BONUS_BODY",
                0x30BA02E9u => "IDS_LOGIN_CONFLICT_DESC",
                0x0BB0E929u => "IDS_LOGIN_CONFLICT_TITLE",
                0x2A70C385u => "IDS_LOGIN_DUPLICATE_DESC",
                0xA71CFFF7u => "IDS_LOGIN_DUPLICATE_TITLE",
                0x59848138u => "IDS_LOGIN_FB_LINK_ERROR_DESC",
                0x9848D430u => "IDS_LOGIN_FB_LINK_ERROR_TITLE",
                0xBD6A0FA8u => "IDS_LOTTERY_BUY",
                0x276AD102u => "IDS_LOTTERY_LEFT_TEXT_A",
                0x276AD101u => "IDS_LOTTERY_LEFT_TEXT_B",
                0x276AD100u => "IDS_LOTTERY_LEFT_TEXT_C",
                0xCCA13680u => "IDS_LOTTERY_RIGHT_TEXT_A",
                0xCCA13683u => "IDS_LOTTERY_RIGHT_TEXT_B",
                0xCCA13682u => "IDS_LOTTERY_RIGHT_TEXT_C",
                0xDCA85FC7u => "IDS_LOTTERY_TRY_AGAIN",
                0xDC3015DBu => "IDS_MAP_EXP_MULT",
                0x05F015DAu => "IDS_MAP_XPL_MULT",
                0x597BD8E2u => "IDS_MESSAGE_INVITE_FRIENDS_BODY_END",
                0x7BAF422Du => "IDS_MESSAGE_INVITE_FRIENDS_BODY_START",
                0x753096F0u => "IDS_MESSAGE_INVITE_FRIENDS_SUBJECT",
                0x48ADAA34u => "IDS_MISSION_HIGH_SCORE",
                0xDBD548ACu => "IDS_MISSION_INFO_BRIEFING",
                0xE505E918u => "IDS_MISSION_INFO_OBJECTIVES",
                0xA353D656u => "IDS_MISSION_INFO_REQUIREMENTS",
                0xCD76A756u => "IDS_MISSION_INFO_SURVIVAL",
                0x4C2428F6u => "IDS_MISSION_INFO_WAVE_SELECT",
                0xAD1D43Au => "IDS_MISSION_PLAY",
                0xC040394Fu => "IDS_MISSION_REQUIRED_ITEMS",
                0xF943E374u => "IDS_MULTIPLAYER_ACTIVE",
                0x15044834u => "IDS_MULTIPLAYER_ACTIVE_VERSUS",
                0xE0B95ABCu => "IDS_MULTIPLAYER_DISABLED_TITLE",
                0x33044085u => "IDS_MULTIPLAYER_ENLIST_DESC",
                0xCFB95DD2u => "IDS_MULTIPLAYER_INACTIVE",
                0xD2EA9E87u => "IDS_MULTIPLAYER_LOGIN_BODY",
                0x2EBF8968u => "IDS_MULTIPLAYER_LOGIN_TITLE",
                0xFBF8B76Au => "IDS_MULTIPLAYER_LOST_CONNECTION_DEAD_BODY",
                0xBF9D04BAu => "IDS_MULTIPLAYER_LOST_CONNECTION_DEAD_TITLE",
                0x86A9F0FAu => "IDS_MULTIPLAYER_LOST_CONNECTION_OPTIONS_BODY",
                0x6A997EBDu => "IDS_MULTIPLAYER_LOST_CONNECTION_OPTIONS_TITLE",
                0xE3F0DB3Du => "IDS_MULTIPLAYER_NETWORK_ACTIVITY",
                0x8BF8A7B4u => "IDS_MULTIPLAYER_OFFLINE_DESC",
                0x7D9ECBADu => "IDS_MULTIPLAYER_PLAYER_DATA_EXCHANGE_BODY",
                0xD9FAC8C2u => "IDS_MULTIPLAYER_PLAYER_DATA_EXCHANGE_TITLE",
                0xBCC2D3DAu => "IDS_MULTIPLAYER_SLOW_CONNECTION",
                0x8CAAA600u => "IDS_MULTIPLAYER_SWITCH_TO_BROTHER_AI",
                0x33F1BDA5u => "IDS_MULTIPLAYER_SWITCH_TO_BROTHER_AI_PAUSE_MENU_BODY",
                0x3F1DAB46u => "IDS_MULTIPLAYER_SWITCH_TO_BROTHER_AI_PAUSE_MENU_TITLE",
                0x67A60C38u => "IDS_MULTIPLAYER_UNAVAILABLE_DESC",
                0xD20767E1u => "IDS_MULTIPLAYER_UNAVAILABLE_DESC_ANDROID",
                0x9E0D8F3Eu => "IDS_MULTIPLAYER_VERSION_CHANGE_DESC_ANDROID",
                0x44546C47u => "IDS_MULTIPLAYER_WRAPUP_ASSISTS",
                0x44327A76u => "IDS_MULTIPLAYER_WRAPUP_DEATHS",
                0x544DEB39u => "IDS_MULTIPLAYER_WRAPUP_KILLS",
                0x5093F384u => "IDS_MULTIPLAYER_WRAPUP_TOTALXP",
                0xABA3C255u => "IDS_MULTIPLAYER_WRAPUP_WAVE_START_ENDLESS",
                0xC046E237u => "IDS_MULTIPLAYER_WRAPUP_WAVE_START_SURVIVAL",
                0x3AA545A3u => "IDS_MULTIPLAYER_WRAPUP_XP",
                0xC7B1A958u => "IDS_MULTIPLAYER_WRAPUP_XPLODIUM",
                0x77BA0099u => "IDS_MUSIC_BODY",
                0xD9BB5E2Fu => "IDS_MUSIC_OFF_GAME",
                0xAD03331Eu => "IDS_MUSIC_ON_GAME",
                0x99C5DD10u => "IDS_NOTIF_TOGGLE_BODY",
                0x0432AC90u => "IDS_NOTIF_TOGGLE_OFF_GAME",
                0x50DBAC04u => "IDS_NOTIF_TOGGLE_ON_GAME",
                0x6BB22EA2u => "IDS_OFFERS",
                0xB0BF67E9u => "IDS_OPENFEINT_BODY",
                0x0BE01F8Eu => "IDS_OPENFEINT_TITLE",
                0x5B1D7DE9u => "IDS_PLANET_REQUIRED_LVL",
                0x6CD504E9u => "IDS_PLAYER_SELECT",
                0xEFEF00D1u => "IDS_POPUP_INCENTIVES_ADCOLONY",
                0x69BBBA22u => "IDS_POPUP_INCENTIVES_TAPJOY",
                0xB69B3ECDu => "IDS_POPUP_INCENTIVES_TITLE",
                0xC5F8F6DEu => "IDS_POPUP_INVITE_FRIENDS_BODY",
                0xD899D256u => "IDS_POPUP_INVITE_FRIENDS_EQUALS",
                0x8AB16671u => "IDS_POPUP_INVITE_FRIENDS_FRIENDS",
                0xADDC5C5Du => "IDS_POPUP_INVITE_FRIENDS_GET_MORE",
                0xBC6D1E0Bu => "IDS_POPUP_INVITE_FRIENDS_INVITE_MORE",
                0x5C806675u => "IDS_POPUP_INVITE_FRIENDS_MONEY",
                0x07467DBCu => "IDS_PUSH_BODY",
                0x5A31E6CBu => "IDS_RATE_APP_BODY_INCENTIVE",
                0x3FC4D6E0u => "IDS_RATE_APP_TITLE",
                0x207A2D7Cu => "IDS_RESMAN_CATEGORY1",
                0x207A2D7Fu => "IDS_RESMAN_CATEGORY2",
                0xDDD8EEEEu => "IDS_RESMAN_COLLECT",
                0x9F483C69u => "IDS_RESMAN_COMMITMENT",
                0x2BF5B7DDu => "IDS_RESMAN_EFFICIENCY",
                0xB20850B4u => "IDS_RESMAN_FACEBOOK_LINKED_BODY",
                0x20937A61u => "IDS_RESMAN_FACEBOOK_LINKED_TITLE",
                0xD06EAF27u => "IDS_RESMAN_INTERVAL0",
                0x08665684u => "IDS_RESMAN_MOMONEY_BODY",
                0x8673195Au => "IDS_RESMAN_MOMONEY_TITLE",
                0x8ACC7574u => "IDS_RESMAN_READY",
                0x7DCC179Fu => "IDS_RESMAN_SIDEBARINFO",
                0x8AC7B1E9u => "IDS_RESMAN_YIELD",
                0x6A606F44u => "IDS_RESUME",
                0xA41DCD1Fu => "IDS_RESUME_BODY",
                0x41CAA0F0u => "IDS_RESUME_TITLE",
                0x746D1F94u => "IDS_SAVE_STATUS_BODY1_FACEBOOK",
                0x45A1C744u => "IDS_SAVE_STATUS_BODY2",
                0x45B7B663u => "IDS_SAVE_STATUS_TITLE",
                0xE3A610B1u => "IDS_SESSION_CHANGE_DESC",
                0x3A71CCA4u => "IDS_SESSION_CHANGE_TITLE",
                0xB16DB0ECu => "IDS_SHOP_ASYNCHRONOUS_COINS_BODY_ANDROID",
                0x4AA61B37u => "IDS_SHOP_ASYNCHRONOUS_GIVE_TITLE_ANDROID",
                0x986A60A5u => "IDS_SHOP_ASYNCHRONOUS_WB_AND_COINS_BODY_ANDROID",
                0xA3F7FAB3u => "IDS_SHOP_ASYNCHRONOUS_WB_BODY_ANDROID",
                0xDDBDFACDu => "IDS_SHOP_ASYNCHRONOUS_WB_CONVERT_ANDROID",
                0x7CAD6663u => "IDS_SHOP_BUY",
                0x2A6F14C7u => "IDS_SHOP_CATEGORY1",
                0x2A6F14C4u => "IDS_SHOP_CATEGORY2",
                0x2A6F14C5u => "IDS_SHOP_CATEGORY3",
                0x2A6F14C2u => "IDS_SHOP_CATEGORY4",
                0xE66D3E74u => "IDS_SHOP_COMMON",
                0x66D15CC5u => "IDS_SHOP_CONVERT",
                0xAF612BBCu => "IDS_SHOP_EQUIP",
                0xE63B37C8u => "IDS_SHOP_FILTER",
                0xCAC620B2u => "IDS_SHOP_FREE",
                0xB823586Eu => "IDS_SHOP_GOOGLE_SERVICE_FAILED_BODY",
                0x8224F7FEu => "IDS_SHOP_GOOGLE_SERVICE_FAILED_TITLE",
                0xAF696860u => "IDS_SHOP_LEVEL",
                0x6B8DE625u => "IDS_SHOP_MOMONEY_BODY",
                0x68FDDCC6u => "IDS_SHOP_MOMONEY_CONV_BODY",
                0x8FCBAD73u => "IDS_SHOP_MOMONEY_CONV_TITLE",
                0x59670054u => "IDS_SHOP_MOMONEY_IAP_BODY",
                0xBBC81343u => "IDS_SHOP_MOMONEY_TITLE",
                0xF3520868u => "IDS_SHOP_NOT_AVAILABLE_REGION_BODY_ANDROID",
                0xDA813150u => "IDS_SHOP_NOT_AVAILABLE_REGION_TITLE_ANDROID",
                0x114DCF96u => "IDS_SHOP_OFFLINE_BODY",
                0x17CA8874u => "IDS_SHOP_OFFLINE_TITLE",
                0xD24B96E4u => "IDS_SHOP_ONSALE_DAY",
                0x24BE6E1Eu => "IDS_SHOP_ONSALE_DAYS",
                0x4B9C22A6u => "IDS_SHOP_ONSALE_FEATURED",
                0x54ECFEAFu => "IDS_SHOP_ONSALE_FEATUREDD_PERCENTAGE_OFF",
                0x24BEA0DFu => "IDS_SHOP_ONSALE_HOUR",
                0x4BFA0DA1u => "IDS_SHOP_ONSALE_HOURS",
                0xDE74125Fu => "IDS_SHOP_ONSALE_LIMITED",
                0x93979D18u => "IDS_SHOP_ONSALE_LIMITED_PERCENTAGE_OFF",
                0xBCF76D21u => "IDS_SHOP_ONSALE_MINUTE",
                0xDF76D248u => "IDS_SHOP_ONSALE_MINUTES",
                0x0A8720D7u => "IDS_SHOP_ONSALE_STANDARD",
                0xDFD8AE33u => "IDS_SHOP_ONSALE_STANDARD_PERCENTAGE_OFF",
                0x740A51B6u => "IDS_SHOP_PREVIEW",
                0xCAC772C2u => "IDS_SHOP_RARE",
                0xCAC7672Bu => "IDS_SHOP_SELL",
                0xE23505F5u => "IDS_SHOP_SELL_PROMPT_BODY",
                0x23462D4Bu => "IDS_SHOP_SELL_PROMPT_TITLE",
                0xAF76CD0Cu => "IDS_SHOP_SORT0",
                0xAF76CD0Du => "IDS_SHOP_SORT1",
                0xE76CD0EAu => "IDS_SHOP_SORT10",
                0xE76CD0EBu => "IDS_SHOP_SORT11",
                0xE76CD0E8u => "IDS_SHOP_SORT12",
                0xE76CD0E9u => "IDS_SHOP_SORT13",
                0xE76CD0EEu => "IDS_SHOP_SORT14",
                0xE76CD0EFu => "IDS_SHOP_SORT15",
                0xE76CD0ECu => "IDS_SHOP_SORT16",
                0xE76CD0EDu => "IDS_SHOP_SORT17",
                0xE76CD0E2u => "IDS_SHOP_SORT18",
                0xAF76CD0Eu => "IDS_SHOP_SORT2",
                0xE76CD0DBu => "IDS_SHOP_SORT21",
                0xAF76CD0Fu => "IDS_SHOP_SORT3",
                0xAF76CD08u => "IDS_SHOP_SORT4",
                0xAF76CD09u => "IDS_SHOP_SORT5",
                0xAF76CD0Au => "IDS_SHOP_SORT6",
                0xAF76CD0Bu => "IDS_SHOP_SORT7",
                0xAF76CD04u => "IDS_SHOP_SORT8",
                0xAF76CD05u => "IDS_SHOP_SORT9",
                0xDE7D1BFEu => "IDS_SHOP_TIMEOUT_BODY_ANDROID",
                0x0B701832u => "IDS_SHOP_TIMEOUT_TITLE_ANDROID",
                0x64EEFD1Bu => "IDS_SHOP_UNAVAILABLE_BODY",
                0x4EF9A3A3u => "IDS_SHOP_UNAVAILABLE_TITLE",
                0x712819B4u => "IDS_SHOP_UPGRADE",
                0x206F0359u => "IDS_SKUBONUS_ITEMNAME",
                0x6A6CC675u => "IDS_SKUBONUS_MSG",
                0x6CDEC0EFu => "IDS_SKUBONUS_TITLE",
                0x1A8A0161u => "IDS_SLEEP_BODY",
                0x10CA0163u => "IDS_SOUND_BODY",
                0xD841395Fu => "IDS_SOUND_OFF_GAME",
                0xAD1C9569u => "IDS_SOUND_ON_GAME",
                0xDAC3D0B8u => "IDS_TAP_TO_DISMISS",
                0x551D77DAu => "IDS_TAPJOY_FEATURED_APP_BODY",
                0x51D10CB0u => "IDS_TAPJOY_FEATURED_APP_TITLE",
                0x1E17F0D0u => "IDS_TAPJOY_FEATURED_APP_TOGGLE",
                0x447DD273u => "IDS_TAPJOY_MSG",
                0x7DCAC4DFu => "IDS_TAPJOY_TITLE",
                0xAB28D5C1u => "IDS_TRANSITION_MISSION_OBJECTIVE_CLEARD",
                0x723F793Du => "IDS_TUTORIAL_BROTHER_ACTIVE_BODY",
                0x23E1E2D2u => "IDS_TUTORIAL_BROTHER_ACTIVE_TITLE",
                0xCC80684Fu => "IDS_TUTORIAL_BROTHERHOOD_BODY",
                0xCB10F5E9u => "IDS_TUTORIAL_BROTHERHOOD_TITLE",
                0x97BC5F30u => "IDS_TUTORIAL_CHALLENGES_BODY",
                0x7BC3821Cu => "IDS_TUTORIAL_CHALLENGES_TITLE",
                0x8ACCC4B3u => "IDS_TUTORIAL_CONTROLS_BODY",
                0xC0B62FACu => "IDS_TUTORIAL_CONTROLS_BODY_PSP",
                0xACDA2A2Du => "IDS_TUTORIAL_CONTROLS_TITLE",
                0x6BE6D98Bu => "IDS_TUTORIAL_DOCKED_CONTROLS_BODY",
                0xBE7BEAA3u => "IDS_TUTORIAL_DOCKED_CONTROLS_TITLE",
                0xBB381298u => "IDS_TUTORIAL_EQUIP_GUNS_BODY",
                0xB387589Eu => "IDS_TUTORIAL_EQUIP_GUNS_TITLE",
                0xD8FBF239u => "IDS_TUTORIAL_EXP_AND_XPL_BODY",
                0x8CA95288u => "IDS_TUTORIAL_EXP_AND_XPL_TITLE",
                0xB043EF85u => "IDS_TUTORIAL_FACEBOOK_LINK_BODY",
                0x04288971u => "IDS_TUTORIAL_FACEBOOK_LINK_TITLE",
                0x95E0A823u => "IDS_TUTORIAL_MAP_BODY",
                0x5D1CF32Cu => "IDS_TUTORIAL_MAP_TITLE",
                0x95C2A573u => "IDS_TUTORIAL_MINIBOSS_BODY",
                0x5C3C362Cu => "IDS_TUTORIAL_MINIBOSS_TITLE",
                0xE281CA49u => "IDS_TUTORIAL_NEW_GUN_BODY",
                0x280AD68Bu => "IDS_TUTORIAL_NEW_GUN_TITLE",
                0x1C28DF42u => "IDS_TUTORIAL_PAYOUT_BODY",
                0xC29B8524u => "IDS_TUTORIAL_PAYOUT_TITLE",
                0x7D33A7A6u => "IDS_TUTORIAL_PLANET_CLEARED_BODY",
                0xD32C0B62u => "IDS_TUTORIAL_PLANET_CLEARED_TITLE",
                0x347D6D7Fu => "IDS_TUTORIAL_REFINERY_BODY",
                0x47C0B6E6u => "IDS_TUTORIAL_REFINERY_TITLE",
                0x001BD036u => "IDS_TUTORIAL_REV_CLEARED_BODY",
                0x02AB7275u => "IDS_TUTORIAL_REV_CLEARED_TITLE",
                0x6A53AA8Fu => "IDS_TUTORIAL_SELECT_BROTHER_BODY",
                0xA52CD9F3u => "IDS_TUTORIAL_SELECT_BROTHER_TITLE",
                0x7FB7A5AAu => "IDS_TUTORIAL_SMARTILLERY_BODY",
                0xA5AFD917u => "IDS_TUTORIAL_SMARTILLERY_BODY_PSP",
                0xF86C2BB2u => "IDS_TUTORIAL_SMARTILLERY_TITLE",
                0x3DC85078u => "IDS_TUTORIAL_STORE_BODY",
                0xDC937699u => "IDS_TUTORIAL_STORE_TITLE",
                0x9005F36Fu => "IDS_TUTORIAL_SWITCH_WEAPON_BODY",
                0xF369F565u => "IDS_TUTORIAL_SWITCH_WEAPON_BODY_PSP",
                0x004947D3u => "IDS_TUTORIAL_SWITCH_WEAPON_TITLE",
                0x2AA6361Du => "IDS_TUTORIAL_XPL_MULT_BODY",
                0xAA7500C7u => "IDS_TUTORIAL_XPL_MULT_TITLE",
                0xCB4CDC0Au => "IDS_UI_BRANCH_1",
                0xCB4CDC09u => "IDS_UI_BRANCH_2",
                0xCB4CDC08u => "IDS_UI_BRANCH_3",
                0xCB4CDC0Fu => "IDS_UI_BRANCH_4",
                0xCB4CDC0Eu => "IDS_UI_BRANCH_5",
                0xCB4CDC0Du => "IDS_UI_BRANCH_6",
                0xCB4CDC0Cu => "IDS_UI_BRANCH_7",
                0xCB4CDC03u => "IDS_UI_BRANCH_8",
                0x4FCF01F4u => "IDS_UPGRADE_BUY_BUCKS",
                0x816162F6u => "IDS_UPGRADE_CRIT",
                0xF133183Fu => "IDS_UPGRADE_CRITICAL_CHANCE_HIGH",
                0x8F1335F4u => "IDS_UPGRADE_CRITICAL_CHANCE_LOW",
                0x8F133447u => "IDS_UPGRADE_CRITICAL_CHANCE_MED",
                0xF1337EA2u => "IDS_UPGRADE_CRITICAL_CHANCE_NONE",
                0xA0076EC3u => "IDS_UPGRADE_CURRENT_LEVEL_TITLE",
                0x6101A5B4u => "IDS_UPGRADE_DAMAGE",
                0x30A1B47Bu => "IDS_UPGRADE_NEXT_LEVEL_TITLE_BRONZE",
                0x9E30ECABu => "IDS_UPGRADE_NEXT_LEVEL_TITLE_GOLD",
                0x31AA9D9Cu => "IDS_UPGRADE_NEXT_LEVEL_TITLE_SILVER",
                0x1604E03Au => "IDS_UPGRADE_POWER",
                0xD816070Fu => "IDS_UPGRADE_RPM",
                0x1606022Cu => "IDS_UPGRADE_SPEED",
                0x160083BDu => "IDS_UPGRADE_TITLE",
                0xA07047B1u => "IDS_USE_NOW",
                0xD6077E61u => "IDS_VERSION_CHANGE_DESC_ANDROID",
                0x3A719CB4u => "IDS_VERSION_CHANGE_TITLE",
                0x76B4A8ACu => "IDS_VERSION_TEXT_FORMATTED",
                0xB4AE55FEu => "IDS_VERSION_TEXT_PLAIN",
                0x8EF92455u => "IDS_WEAPONMASTERY_CRITICAL_HIT",
                0x1E4FB80Au => "IDS_WEAPONMASTERY_STORE_MASTERY_CRITICAL_CHANCE",
                0x80E129C3u => "IDS_WEAPONMASTERY_STORE_MASTERY_CRITICAL_CHANCE_HIGH",
                0xB80E66E8u => "IDS_WEAPONMASTERY_STORE_MASTERY_CRITICAL_CHANCE_LOW",
                0xB80E675Bu => "IDS_WEAPONMASTERY_STORE_MASTERY_CRITICAL_CHANCE_MED",
                0x750AD96Au => "IDS_WEAPONMASTERY_STORE_TITLE",
                0x4DB5BD7Bu => "IDS_WRAPUP_BEST_STREAK",
                0xA4FE609Eu => "IDS_WRAPUP_DEATH_MATCH_DRAW",
                0xA4FEFCBAu => "IDS_WRAPUP_DEATH_MATCH_LOSS",
                0xA4FF371Du => "IDS_WRAPUP_DEATH_MATCH_QUIT",
                0x9A4FF5B3u => "IDS_WRAPUP_DEATH_MATCH_WIN",
                0x252057DAu => "IDS_WRAPUP_EXPERIENCE",
                0x57DF928Fu => "IDS_WRAPUP_EXPERIENCE_BRO",
                0xB6DDFDA3u => "IDS_WRAPUP_INFO_CASUALTIES",
                0x36E43261u => "IDS_WRAPUP_INFO_OBJECTIVES",
                0x76D0A9F5u => "IDS_WRAPUP_INFO_OVERVIEW",
                0xD4D5FEC2u => "IDS_WRAPUP_KILLS",
                0x57B26657u => "IDS_WRAPUP_LEADERBOARD",
                0xD04CFA48u => "IDS_WRAPUP_MP_ADD_BRO",
                0xD12A8B34u => "IDS_WRAPUP_MP_ASSISTS",
                0x7D549401u => "IDS_WRAPUP_MP_DEATHS",
                0x27DAF5DEu => "IDS_WRAPUP_MP_KILLS",
                0xC9ECCF4Du => "IDS_WRAPUP_MP_REPLAY_EXIT",
                0x3B8CFECEu => "IDS_WRAPUP_MP_REPLAY_REQUESTED",
                0xC349C986u => "IDS_WRAPUP_MP_REPLAY1",
                0xC349C985u => "IDS_WRAPUP_MP_REPLAY2",
                0x70A53425u => "IDS_WRAPUP_NEW_HIGH_SCORE",
                0x842D8F17u => "IDS_WRAPUP_OBJECTIVES",
                0x35C71227u => "IDS_WRAPUP_OBJECTIVES_COMPLETED",
                0x236E00E5u => "IDS_WRAPUP_OBJECTIVES_FAILED",
                0x22BAFF71u => "IDS_WRAPUP_OBJECTIVES_SUCCESS",
                0xB56D627Bu => "IDS_WRAPUP_PERFECT_WAVES",
                0x179ED6F1u => "IDS_WRAPUP_REVOLUTION_WAVE",
                0xD4CD5C34u => "IDS_WRAPUP_SCORE",
                0xF1562CE0u => "IDS_WRAPUP_SURVIVAL_TIME",
                0x0E6B1215u => "IDS_WRAPUP_TOTAL_KILLS",
                0xDACDD051u => "IDS_WRAPUP_WAVE_CLEARED",
                0x76EE2151u => "IDS_WRAPUP_XPLODIUM",
                0xD483DD77u => "IDS_XPLODIUM",
                0xEFDF737Au => "IDS_ACHIEVEMENT_COMPLETE_WAVES_WITHOUT_DEATH_A",
                0xEFDF7379u => "IDS_ACHIEVEMENT_COMPLETE_WAVES_WITHOUT_DEATH_B",
                0xEFDF7378u => "IDS_ACHIEVEMENT_COMPLETE_WAVES_WITHOUT_DEATH_C",
                0xAFB2EB2Au => "IDS_ACHIEVEMENT_COMPLETE_PERFECT_WAVES_A",
                0xAFB2EB29u => "IDS_ACHIEVEMENT_COMPLETE_PERFECT_WAVES_B",
                0xAFB2EB28u => "IDS_ACHIEVEMENT_COMPLETE_PERFECT_WAVES_C",
                0xE5890F52u => "IDS_ACHIEVEMENT_SERVICE_TARGETS_WITH_PISTOL_A",
                0x3C4D1BDFu => "IDS_ACHIEVEMENT_SERVICE_TARGETS_WITH_RIFLE_A",
                0x5799758Cu => "IDS_ACHIEVEMENT_SERVICE_TARGETS_WITH_SHOTGUN_A",
                0xCC88E752u => "IDS_ACHIEVEMENT_SERVICE_TARGETS_WITH_SPREAD_A",
                0x268BA7DFu => "IDS_ACHIEVEMENT_SERVICE_TARGETS_WITH_HEAVY_A",
                0xDCE6378Du => "IDS_ACHIEVEMENT_SERVICE_TARGETS_WITH_SPECIAL_A",
                0xE2C8D107u => "IDS_ACHIEVEMENT_SERVICE_TARGETS_WITH_BEAM_A",
                0x7639A93Bu => "IDS_ACHIEVEMENT_SERVICE_TARGETS_A",
                0x7639A938u => "IDS_ACHIEVEMENT_SERVICE_TARGETS_B",
                0x7639A939u => "IDS_ACHIEVEMENT_SERVICE_TARGETS_C",
                0x7639A93Eu => "IDS_ACHIEVEMENT_SERVICE_TARGETS_D",
                0x74E93BE8u => "IDS_ACHIEVEMENT_REACH_LEVEL_A",
                0x74E93BEBu => "IDS_ACHIEVEMENT_REACH_LEVEL_B",
                0x74E93BEAu => "IDS_ACHIEVEMENT_REACH_LEVEL_C",
                0x74E93BEDu => "IDS_ACHIEVEMENT_REACH_LEVEL_D",
                0x729282D8u => "IDS_ACHIEVEMENT_PURCHASE_ANY_ITEM_IN_STORE",
                0xC310EE3Au => "IDS_ACHIEVEMENT_PURCHASE_GUNS_A",
                0x77C2FE92u => "IDS_ACHIEVEMENT_PURCHASE_ARMORS_A",
                0x68F854CAu => "IDS_ACHIEVEMENT_PURCHASE_POWERUPS_A",
                0xFB7211E3u => "IDS_ACHIEVEMENT_SAVE_COINS_A",
                0xFB7211E0u => "IDS_ACHIEVEMENT_SAVE_COINS_B",
                0xFB7211E1u => "IDS_ACHIEVEMENT_SAVE_COINS_C",
                0x5F7D54F6u => "IDS_ACHIEVEMENT_COMPLETE_REVOLUTION_A",
                0x5F7D54F5u => "IDS_ACHIEVEMENT_COMPLETE_REVOLUTION_B",
                0x724586F6u => "IDS_ACHIEVEMENT_ABSORB_DAMAGE_WITH_GREEN_SHIELD_A",
                0xBCE4AA64u => "IDS_ACHIEVEMENT_ENEMIES_KILLED_BY_SHOCK_AWSOME_A",
                0xD596D84Eu => "IDS_ACHIEVEMENT_ENEMIES_KILLED_BY_FRENZY_A",
                0x23B3F163u => "IDS_ACHIEVEMENT_ONE_WAVE_MANY_GUNS",
                0x63709431u => "IDS_ACHIEVEMENT_UNLOCK_ZOMBIES",
                0x4FA1F6B7u => "IDS_ACHIEVEMENT_COMPLETE_ZOMBIES_A",
                0x4FA1F6B4u => "IDS_ACHIEVEMENT_COMPLETE_ZOMBIES_B",
                0x0B7E14ECu => "IDS_ACHIEVEMENT_STREAK_ZOMBIES_A",
                0x0B7E14EFu => "IDS_ACHIEVEMENT_STREAK_ZOMBIES_B",
                0xE2770F81u => "IDS_ACHIEVEMENT_NUKE_ZOMBIES",
                0x5247A3B8u => "IDS_ACHIEVEMENT_BRO_CHALLENGE_A",
                0xD93DEB14u => "IDS_ACHIEVEMENT_BRO_BUFF_A",
                0x9509732Au => "IDS_ACHIEVEMENT_CRITICAL_HIT_A",
                0x7A466C09u => "IDS_ACHIEVEMENT_DAILY_BONUS_A",
                0xCC589F21u => "IDS_ACHIEVEMENT_USE_AUTOAIM_A",
                0xD7C36B8Fu => "IDS_ACHIEVEMENT_FRIEND_GIFT_A",
                0x02D33DD9u => "IDS_ACHIEVEMENT_HUNDRUDS",
                0xF7921E11u => "IDS_ACHIEVEMENT_THE_BIG_L",
                0x6A6EF6F6u => "IDS_ACHIEVEMENT_TIME_FOR_DEATH",
                0x777A436Du => "IDS_ACHIEVEMENT_WEAPON_MASTER",
                0x58CCF577u => "IDS_ACHIEVEMENT_LOOK_MOM",
                0x1926B4A2u => "IDS_ACHIEVEMENT_YEROC_SINA",
                0x2F66FEF0u => "IDS_ACHIEVEMENT_BABE_O_RAMA",
                0x3296A2F1u => "IDS_ACHIEVEMENT_DEATH_ROWS",
                0x5F235F59u => "IDS_ACHIEVEMENT_FEAR_ME",
                _ => "[unknown]",
            };
        }

        public static (uint, byte[]) DecodeResource(byte[] data)
        {
            if (data.Length >= 4)
            {
                ReadOnlySpan<byte> dataSpan = data.AsSpan();
                ref byte bas = ref MemoryMarshal.GetReference(dataSpan);
                uint fst = Unsafe.ReadUnaligned<uint>(ref bas);
                if (fst == 0x4)
                {
                    return (1, data[0x4..]);
                }
                else if (fst == 0x800004 && dataSpan.Length >= 0xE && Unsafe.ReadUnaligned<uint>(ref Unsafe.Add(ref bas, 0x8)) == dataSpan.Length - 0xC && Unsafe.ReadUnaligned<ushort>(ref Unsafe.Add(ref bas, 0xC)) == 0xDA78)
                {
                    int decomSize = Unsafe.ReadUnaligned<int>(ref Unsafe.Add(ref bas, 0x4));
                    using (MemoryStream input = new MemoryStream(data[0xC..]))
                    using (ZLibStream zs = new ZLibStream(input, CompressionMode.Decompress))
                    using (MemoryStream output = new MemoryStream(decomSize))
                    {
                        zs.CopyTo(output);
                        if (output.Position != decomSize)
                        {
                            throw new InvalidDataException($"Decompressed size mismatch! Expected {decomSize}, got {output.Position}");
                        }
                        return (2, output.ToArray());
                    }
                }
                else
                {
                    throw new InvalidDataException("Unknown format!");
                }
            }
            else
            {
                throw new InvalidDataException("Invalid data!");
            }
        }

        public static byte[] EncodeResource(byte[] rawData, uint format)
        {
            switch (format)
            {
                case 1:
                    // none
                    return [0x04, 0x00, 0x00, 0x00, ..rawData];
                case 2:
                    // zlib
                    using (MemoryStream result = new MemoryStream(rawData.Length))
                    {
                        result.Write([0x04, 0x00, 0x80, 0x00]);
                        result.Write(BitConverter.GetBytes(rawData.Length));
                        result.Write([0x00, 0x00, 0x00, 0x00]);
                        using (ZLibStream zs = new ZLibStream(result, CompressionLevel.SmallestSize, true))
                        {
                            zs.Write(rawData.AsSpan());
                        }
                        int numBytesWritten = (int)result.Position - 0xC;
                        result.Seek(0x8, SeekOrigin.Begin);
                        result.Write(BitConverter.GetBytes(numBytesWritten));
                        return result.ToArray();
                    }
                default:
                    throw new ArgumentException($"Unknown format: {format}!");
            }
        }

        public static int[] FindSequence(List<byte> data, byte[] pattern)
        {
            List<int> matchesList = [];
            if (pattern.Length <= data.Count)
            {
                bool allSame;
                for (int i = 0; i <= data.Count - pattern.Length; i++)
                {
                    allSame = true;
                    for (int j = 0; j < pattern.Length; j++)
                    {
                        if (data[i + j] != pattern[j])
                        {
                            allSame = false;
                            break;
                        }
                    }
                    if (allSame)
                    {
                        matchesList.Add(i);
                    }
                }
            }
            return matchesList.ToArray();
        }

        public static int[] FindSequence(ReadOnlySpan<byte> data, byte[] pattern)
        {
            List<int> matchesList = [];
            if (pattern.Length <= data.Length)
            {
                bool allSame;
                for (int i = 0; i <= data.Length - pattern.Length; i++)
                {
                    allSame = true;
                    for (int j = 0; j < pattern.Length; j++)
                    {
                        if (data[i + j] != pattern[j])
                        {
                            allSame = false;
                            break;
                        }
                    }
                    if (allSame)
                    {
                        matchesList.Add(i);
                    }
                }
            }
            return matchesList.ToArray();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int GetSmallestFifteenBits(int id)
        {
            return id & 0x7FFF;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int GetSmallestFifteenBits(uint id)
        {
            return (int)(id & 0x7FFF);
        }

        public static uint GetHash(string str)
        {
            uint num = (uint)str.Length;
            foreach (char c in str)
            {
                num = BitOperations.RotateLeft(num, 4) ^ c;
            }
            return num;
        }

        private static string SerializeArrayDimension(Array arr, int dim, int[] coordinates)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder("[");
            if (dim < arr.Rank - 1)
            {
                int startingIndex = arr.GetLowerBound(dim);
                sb.Append(string.Join(',', Enumerable.Range(startingIndex, arr.GetUpperBound(dim) - startingIndex + 1).Select((index, count) => { coordinates[dim] = index; return SerializeArrayDimension(arr, dim + 1, coordinates); })));
            }
            else
            {
                int startingIndex = arr.GetLowerBound(dim);
                sb.Append(string.Join(',', Enumerable.Range(startingIndex, arr.GetUpperBound(dim) - startingIndex + 1).Select((index, count) => {
                    coordinates[dim] = index;
                    object? obj = arr.GetValue(coordinates);
                    if (obj is string str)
                    {
                        return "\"" + System.Text.Json.JsonEncodedText.Encode(str).ToString() + "\"";
                    }
                    else if (obj is Array subarr)
                    {
                        return SerializeArray(subarr);
                    }
                    else if (obj is bool bo)
                    {
                        return bo.ToString().ToLower();
                    }
                    else
                    {
                        return obj?.ToString() ?? "";
                    }

                })));
            }
            sb.Append(']');
            return sb.ToString();
        }

        public static string SerializeArray(Array arr)
        {
            return SerializeArrayDimension(arr, 0, new int[arr.Rank]);
        }

#if DEBUG
        public static bool IsEligibleForDict(ReadOnlySpan<byte> data)
        {
            if (data.Length >= 0xC)
            {
                ref byte startPos = ref MemoryMarshal.GetReference(data);
                uint count = Unsafe.ReadUnaligned<uint>(ref startPos);
                if (data.Length == (count * 8) + 4)
                {
                    uint[] keys = new uint[count];
                    for (int i = 0; i < count; i++)
                    {
                        keys[i] = Unsafe.ReadUnaligned<uint>(ref Unsafe.Add(ref startPos, (i * 8) + 4));
                    }
                    if (keys.Contains(Constants.dictKeyInitData) && keys.Contains(Constants.dictKeyGameTocKeyset) && keys.Contains(Constants.dictKeyObjectScriptCounts) && keys.Contains(Constants.dictKeySpriteGluPackCount) && keys.Contains(Constants.dictKeySpriteGluSpriteCount) && keys.Contains(Constants.dictKeySpriteGluSpriteMapCount) && keys.Contains(Constants.dictKeySpriteGluArchetypeCount) && keys.Contains(Constants.dictKeySpriteGluBinaryGlobal) && keys.Contains(Constants.dictKeySpriteGluBinaryArchetype000))
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
#endif
    }
}