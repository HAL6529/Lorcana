using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_216_JA_06 : CardInfo
{
    public CardInfo_216_JA_06()
    {
        this.cardNo = "216_JA_06";
        this.inkCost = 3;
        this.availableInk = false;
        this.cardName1 = "島があるのも俺のおかげ";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.WietseTreurniet;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.Moana;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "（コスト３以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n あなたのデッキからロケーション・カード１枚を探してプレイヤー全員に公開し、手札に加える。その後、デッキをシャッフルする。";
    }
}
