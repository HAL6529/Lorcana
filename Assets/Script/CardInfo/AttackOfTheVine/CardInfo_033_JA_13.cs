using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_033_JA_13 : CardInfo
{
    public CardInfo_033_JA_13()
    {
        this.cardNo = "033_JA_13";
        this.inkCost = 5;
        this.availableInk = true;
        this.cardName1 = "本当の自分を隠さないで";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.Koni;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AttackOfTheVine;
        this.title = EnumController.Title.TurningRed;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "合唱５（あなたやあなたのチームメイトのキャラクターをコストの合計が５以上になるように好きな数(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n 好きな数のあなたのキャラクターから合計４ダメージまで取り除く。この方法で取り除かれたダメージと同じ数のロアを得る。";
    }
}
