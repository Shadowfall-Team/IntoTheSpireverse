using BaseLib.Abstracts;
using BaseLib.Patches.UI;
using Godot;
using IntoTheSpireverse.IntoTheSpireverseCode.Character.ShadowIronclad.Cards;
using IntoTheSpireverse.IntoTheSpireverseCode.Character.ShadowIronclad.Relics;
using IntoTheSpireverse.IntoTheSpireverseCode.Extensions;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Characters;

namespace IntoTheSpireverse.IntoTheSpireverseCode.Character.ShadowIronclad;

public class ShadowIronclad : PlaceholderCharacterModel, IAltCharacter, IParallelStoneCharacter
{
    public override string PlaceholderID => "ironclad";
    public const string CharacterId = "IntoTheSpireverse";

    public static readonly Color Color = StsColors.red;
    public override Color NameColor => Color;
    public override Color EnergyLabelOutlineColor => new("801212");
    public override Color DialogueColor => new("2F0E10");
    public override Color MapDrawingColor => new("4A1518");
    public override Color RemoteTargetingLineColor => new("99000a");
    public override Color RemoteTargetingLineOutline => MapDrawingColor;

    public override CharacterGender Gender => CharacterGender.Masculine;

    public override bool HideFromVanillaCharacterSelect => true;
    public override bool AllowInVanillaRandomCharacterSelect => true;

    public CharacterModel BaseCharacterModel => ModelDb.Character<Ironclad>();
    public int ParallelStoneMaxHpChange => -15;

    public IEnumerable<(CardModel Own, CardModel BaseGame)> DuplicateCardPairs =>
    [
        (ModelDb.Card<FlameBarrierShadow>(), ModelDb.Card<FlameBarrier>())
    ];

    public override int StartingHp => 80;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeIronclad>(),
        ModelDb.Card<StrikeIronclad>(),
        ModelDb.Card<StrikeIronclad>(),
        ModelDb.Card<StrikeIronclad>(),
        ModelDb.Card<DefendIronclad>(),
        ModelDb.Card<DefendIronclad>(),
        ModelDb.Card<DefendIronclad>(),
        ModelDb.Card<DefendIronclad>(),
        ModelDb.Card<TerraFirma>(),
        ModelDb.Card<Bore>(),
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<HeartOfStone>()
    ];

    public override CardPoolModel CardPool => ModelDb.CardPool<ShadowIroncladCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<ShadowIroncladRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<ShadowIroncladPotionPool>();

    /*  PlaceholderCharacterModel will utilize placeholder basegame assets for most of your character assets until you
        override all the other methods that define those assets.
        These are just some of the simplest assets, given some placeholders to differentiate your character with.
        You don't have to, but you're suggested to rename these images. */

    public override string CustomIconPath => "res://IntoTheSpireverse/scenes/character_icons/shadowironclad_icon.tscn";
    public override string CustomIconTexturePath => "character_icon_ironclad.png".GranitecladPath();
    public override string CustomCharacterSelectIconPath => "char_select_ironclad.png".GranitecladPath();
    public override string CustomArmPointingTexturePath => "multiplayer_hand_ironclad_point.png".GranitecladPath();
    public override string CustomArmRockTexturePath => "multiplayer_hand_ironclad_rock.png".GranitecladPath();
    public override string CustomArmPaperTexturePath => "multiplayer_hand_ironclad_paper.png".GranitecladPath();
    public override string CustomArmScissorsTexturePath => "multiplayer_hand_ironclad_scissors.png".GranitecladPath();
    public override string CustomMapMarkerPath => "map_marker_ironclad.png".GranitecladPath();
    public override RelicIconData CustomYummyCookie => new(
        "ironclad/big/cookie_tectonic.png".RelicImagePath(),
        "ironclad/cookie_tectonic.png".RelicImagePath(),
        "ironclad/cookie_tectonic_outline.png".RelicImagePath());

    public override string CustomVisualPath => "res://IntoTheSpireverse/scenes/creature_visuals/shadowironclad.tscn";
    public override string CustomCharacterSelectBg => "res://IntoTheSpireverse/scenes/screens/char_select/shadowironclad.tscn";
    public override string CustomRestSiteAnimPath => "res://IntoTheSpireverse/scenes/rest_site/shadowironclad_rest_site.tscn";
    public override string CustomMerchantAnimPath => "res://IntoTheSpireverse/scenes/merchant/shadowironclad_merchant.tscn";

    // public override string CustomCharacterSelectLockedIconPath => "char_select_char_name_locked.png".CharacterUiPath();
    // public override string CustomMapMarkerPath => "map_marker_char_name.png".CharacterUiPath();
}
