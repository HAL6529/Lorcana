using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_080_JA_01 : CardInfo
{
    public CardInfo_080_JA_01()
    {
        this.cardNo = "080_JA_01";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "イアーゴ";
        this.cardName2 = "やかましいオウム";
        this.power = 1;
        this.toughness = 4;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.BrianWeisz;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Ally };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.Aladdin;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【ナニ考えてんだよ！】(エグザード)：キャラクター１体を選び、そのキャラクターはそれのプレイヤーの次のターンの間、暴勇を得る。（暴勇を持つキャラクターはクエストできず、可能ならチャレンジする。）";
    }
}
