using BaseLib.Abstracts;
using BaseLib.Patches.UI;
using Godot;
using IntoTheSpireverse.IntoTheSpireverseCode.Character.ShadowRegent.Cards;
using IntoTheSpireverse.IntoTheSpireverseCode.Character.ShadowRegent.Relics;
using IntoTheSpireverse.IntoTheSpireverseCode.Extensions;
using MegaCrit.Sts2.Core.Animation;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;
using VanillaKinglyKick = MegaCrit.Sts2.Core.Models.Cards.KinglyKick;
using VanillaKinglyPunch = MegaCrit.Sts2.Core.Models.Cards.KinglyPunch;
using VanillaSupermassive = MegaCrit.Sts2.Core.Models.Cards.Supermassive;

namespace IntoTheSpireverse.IntoTheSpireverseCode.Character.ShadowRegent;

public class ShadowRegent : PlaceholderCharacterModel, IAltCharacter, IParallelStoneCharacter
{
    public override string PlaceholderID => "regent";
    public const string CharacterId = "IntoTheSpireverse";

    public static readonly Color Color = StsColors.darkBlue;
    public override Color NameColor => Color;
    public override Color EnergyLabelOutlineColor => new("784000FF");
    public override Color DialogueColor => new("2d1c51");
    public override Color MapDrawingColor => new("180593");
    public override Color RemoteTargetingLineColor => new("7760d6");
    public override Color RemoteTargetingLineOutline => MapDrawingColor;

    public override CharacterGender Gender => CharacterGender.Masculine;

    // public override string? CustomCharacterSelectIconPath => "IntoTheSpireverse/images/charui/char_select_char_name.png";

    public override bool HideFromVanillaCharacterSelect => true;
    public override bool AllowInVanillaRandomCharacterSelect => true;

    public CharacterModel BaseCharacterModel => ModelDb.Character<Regent>();
    public int ParallelStoneMaxHpChange => 5;

    public IEnumerable<(CardModel Own, CardModel BaseGame)> DuplicateCardPairs =>
    [
        (ModelDb.Card<KinglyKick>(), ModelDb.Card<VanillaKinglyKick>()),
        (ModelDb.Card<KinglyPunch>(), ModelDb.Card<VanillaKinglyPunch>()),
        (ModelDb.Card<Supermassive>(), ModelDb.Card<VanillaSupermassive>())
    ];

    public override int StartingHp => 75;

    public override CardPoolModel CardPool => ModelDb.CardPool<ShadowRegentCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<ShadowRegentRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<ShadowRegentPotionPool>();

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeCaptain>(),
        ModelDb.Card<StrikeCaptain>(),
        ModelDb.Card<StrikeCaptain>(),
        ModelDb.Card<StrikeCaptain>(),
        ModelDb.Card<DefendCaptain>(),
        ModelDb.Card<DefendCaptain>(),
        ModelDb.Card<DefendCaptain>(),
        ModelDb.Card<DefendCaptain>(),
        ModelDb.Card<StarCharts>(),
        ModelDb.Card<LoadTheCannon>(),
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<CaptainsHat>()
    ];

    public override string CustomIconPath => "res://IntoTheSpireverse/scenes/character_icons/shadowregent_icon.tscn";
    public override string CustomIconTexturePath => "captain_icon.png".ShadowRegentPath();
    public override string CustomCharacterSelectIconPath => "char_select_regent.png".ShadowRegentPath();
    public override string CustomArmPointingTexturePath => "captain_hand_point.png".ShadowRegentPath();
    public override string CustomArmRockTexturePath => "captain_hand_stone.png".ShadowRegentPath();
    public override string CustomArmPaperTexturePath => "captain_hand_paper.png".ShadowRegentPath();
    public override string CustomArmScissorsTexturePath => "captain_hand_scissors.png".ShadowRegentPath();
    public override string CustomMapMarkerPath => "map_marker_regent.png".ShadowRegentPath();
    public override RelicIconData CustomYummyCookie => new(
        "regent/big/cookie_captain.png".RelicImagePath(),
        "regent/cookie_captain.png".RelicImagePath(),
        "regent/cookie_captain_outline.png".RelicImagePath());

    public override string CustomVisualPath => "res://IntoTheSpireverse/scenes/creature_visuals/shadowregent.tscn";
    public override string CustomCharacterSelectBg => "res://IntoTheSpireverse/scenes/screens/char_select/shadowregent.tscn";
    public override string CustomRestSiteAnimPath => "res://IntoTheSpireverse/scenes/rest_site/shadowregent_rest_site.tscn";
    public override string CustomMerchantAnimPath => "res://IntoTheSpireverse/scenes/merchant/shadowregent_merchant.tscn";

    protected override List<(AnimState, string)> AnimationStates =>
    [
        (new AnimState("attack"), "Attack"),
        (new AnimState("hurt"), "Hit"),
        (new AnimState("cast"), "Cast"),
        (new AnimState("cast"), "PowerUp"),
        (new AnimState("attack_sovereign"), "sovereignBladeTrigger")
    ];
}
