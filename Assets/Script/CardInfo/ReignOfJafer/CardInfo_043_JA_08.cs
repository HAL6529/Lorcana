using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_043_JA_08 : CardInfo
{
    public CardInfo_043_JA_08()
    {
        this.cardNo = "043_JA_08";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "どんな苦労も平気なの";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.PaulineVoss;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ReignOfJafar;
        this.title = EnumController.Title.ThePrincessAndTheFrog;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "（コスト２以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n キャラクター１体を選び、あなたの次のターンの始めまで、-４(攻撃力)する。";
    }
}
