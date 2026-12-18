using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_093_JA_07 : CardInfo
{
    public CardInfo_093_JA_07()
    {
        this.cardNo = "093_JA_07";
        this.inkCost = 6;
        this.availableInk = true;
        this.cardName1 = "バジル";
        this.cardName2 = "秘かな内通者";
        this.power = 3;
        this.toughness = 6;
        this.lore = 3;
        this.illustrator = EnumController.Illustrator.ValerioBuonfantino;
        this.classList = new List<EnumController.Class> { EnumController.Class.DreamBorn, EnumController.Class.Hero, EnumController.Class.Detective };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ArchaziasIsland;
        this.title = EnumController.Title.TheGreatMouseDetective;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【おびき寄せ】このキャラクターがクエストするたび、ダメージを受けている対戦相手のキャラクター全員はそれらのキャラクターのプレイヤーの次のターンの間、暴勇を得る。（暴勇を持つキャラクターはクエストできず、可能ならチャレンジする。）";
    }
}
