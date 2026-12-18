using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PanelPicture : MonoBehaviour
{
    public Image base1;
    public Image base2;
    public Image base1_forDual;
    public Image base2_forDual;
    public Image m_image;
    public Image favoriteBtn_image;
    public Image attack_image;
    public Image toughness_image;
    public Image lores_image;
    public Image class_image;
    public Image class_image_forDual;
    public Image rarity_image;

    public Text t_cost;
    public Text t_cardName;
    public Text t_cardName2;
    public Text t_expantion;
    public Text t_title;
    public Text t_attack;
    public Text t_toughness;
    public Text t_lores;
    public Text t_class;
    public Text cardText;

    public Sprite FavoriteOn;
    public Sprite FavoriteOff;

    public RectTransform Parent;
    public RectTransform parent;
    public RectTransform Button_Header;
    public RectTransform Button_Favorite;
    public RectTransform Button_Close;
    public RectTransform parent_card;
    public RectTransform parent_card_upper;
    public RectTransform parent_card_upper_upper_image;
    public RectTransform parent_card_upper_upper_explanation;
    public RectTransform parent_card_upper_upper_explanation_costheader;
    public RectTransform parent_card_upper_upper_explanation_costheader_cost;
    public RectTransform parent_card_upper_upper_explanation_cardText;
    public RectTransform parent_card_upper_upper_explanation_cardText_forDual;
    public RectTransform parent_card_upper_upper_explanation_cardText_text;
    public RectTransform parent_card_upper_upper_explanation_cardText2;
    public RectTransform parent_card_upper_upper_explanation_cardText2_cardName2;
    public RectTransform parent_card_upper_upper_explanation_cardText2_cardName2_forDual;
    public RectTransform parent_card_upper_upper_explanation_cardText2_cardName2_text;
    public RectTransform parent_card_upper_upper_explanation_cardText2_cardName2_space;
    public RectTransform parent_card_upper_upper_explanation_cardText2_cardName2_expantion;
    public RectTransform parent_card_upper_upper_explanation_cardText2_cardName2_space2;
    public RectTransform parent_card_upper_upper_explanation_cardText2_cardName2_title;
    public RectTransform parent_card_upper_upper_explanation_cardText2_right;
    public RectTransform parent_card_upper_upper_explanation_cardText2_right_status;
    public RectTransform parent_card_upper_upper_explanation_cardText2_right_status_status;
    public RectTransform parent_card_upper_upper_explanation_cardText2_right_status_status_attack;
    public RectTransform parent_card_upper_upper_explanation_cardText2_right_status_status_attack_text;
    public RectTransform parent_card_upper_upper_explanation_cardText2_right_status_status_toughness;
    public RectTransform parent_card_upper_upper_explanation_cardText2_right_status_status_toughness_text;
    public RectTransform parent_card_upper_upper_explanation_cardText2_right_status_lores;
    public RectTransform parent_card_upper_upper_explanation_cardText2_right_status_lores_lores;
    public RectTransform parent_card_upper_upper_explanation_cardText2_right_status_lores_lores_lores;
    public RectTransform parent_card_upper_class;
    public RectTransform parent_card_upper_class_forDual;
    public RectTransform parent_card_upper_class_text;
    public RectTransform parent_card_upper_rare;
    public RectTransform parent_card_upper_rare_image;
    public RectTransform parent_card_lower;
    public RectTransform parent_card_lower_scrollView;
    public RectTransform parent_card_lower_scrollView_content;
    public RectTransform parent_card_lower_scrollView_content_text;

    private CardInfo c;

    ExtendUtil m_ExtendUtil = new ExtendUtil();

    public SaveDataStatic m_SaveDataStatic = new SaveDataStatic();

    private bool favoriteBtn = false;

    [SerializeField] private Menu_ConvertSpriteFromCardNo m_Menu_ConvertSpriteFromCardNo;
    [SerializeField] private EditCardPanelManager m_EditCardPanelManager;

    public void SetView(CardInfo m_CardInfo)
    {
        c = m_CardInfo;
        m_image.sprite = m_Menu_ConvertSpriteFromCardNo.ConvertSpriteFromCardNo(m_CardInfo.GetCardNo());
        t_cost.text = m_CardInfo.GetInkCost().ToString();
        t_cardName.text = m_CardInfo.GetCardName1();
        t_cardName2.text = m_CardInfo.GetCardName2();
        t_expantion.text = m_ExtendUtil.ConvertToStringFromExpantion(m_CardInfo.GetExpantion());
        t_title.text = m_ExtendUtil.ConvertToStringFromTitle(m_CardInfo.GetTitle());

        if (m_CardInfo.GetType() == EnumController.Type.Character || m_CardInfo.GetType() == EnumController.Type.Location)
        {
            t_attack.text = m_CardInfo.GetPower().ToString();
            t_toughness.text = m_CardInfo.GetToughness().ToString();
        }
        else
        {
            t_attack.text = "";
            t_toughness.text = "";
        }

        UpdateLore();
        t_class.text = m_ExtendUtil.EditClass(m_CardInfo);
        UpdateRare();
        UpdateColor();
        UpdateColor2();
        cardText.text = m_CardInfo.GetCardText();

        this.gameObject.SetActive(true);
        if(m_CardInfo.GetCardNo() == m_SaveDataStatic.GetFavoriteCardInfo().GetCardNo())
        {
            favoriteBtn = true;
        }
        else
        {
            favoriteBtn = false;
        }

        parent_card_lower_scrollView_content_text.sizeDelta = new Vector2(parent_card_lower_scrollView_content_text.sizeDelta.x, LayoutUtility.GetPreferredHeight(parent_card_lower_scrollView_content_text));
        if (parent_card_lower_scrollView.sizeDelta.y > parent_card_lower_scrollView_content_text.sizeDelta.y)
        {
            parent_card_lower_scrollView_content.sizeDelta = new Vector2(parent_card_lower_scrollView_content.sizeDelta.x, parent_card_lower_scrollView.sizeDelta.y);
        }
        else
        {
            parent_card_lower_scrollView_content.sizeDelta = new Vector2(parent_card_lower_scrollView_content.sizeDelta.x, parent_card_lower_scrollView_content_text.sizeDelta.y);
        }
        ChangeFavoriteBtnSprite();
    }

    public void onCloseBtn()
    {
        this.gameObject.SetActive(false);
    }

    public void onFavoriteBtn()
    {
        if (favoriteBtn)
        {
            favoriteBtn = false;
            CardInfo favoriteCard = new CardInfo();
            m_SaveDataStatic.SetFavoriteCardInfo(favoriteCard);
        }
        else
        {
            favoriteBtn = true;
            m_SaveDataStatic.SetFavoriteCardInfo(c);
        }
        ChangeFavoriteBtnSprite();
    }

    private void ChangeFavoriteBtnSprite()
    {
        if (favoriteBtn)
        {
            favoriteBtn_image.sprite = FavoriteOn;
        }
        else
        {
            favoriteBtn_image.sprite = FavoriteOff;
        }
    }

    private void UpdateLore()
    {
        int cnt = c.GetLore();
        if (cnt > 0)
        {
            lores_image.color = new Color(1, 1, 1, 220f / 255f);
            t_lores.text = cnt.ToString();
        }
        else
        {
            lores_image.color = new Color(1, 1, 1, 0);
            t_lores.text = "";
        }
    }

    private void UpdateRare()
    {
        switch (c.GetRare())
        {
            case EnumController.Rare.Common:
                rarity_image.sprite = m_EditCardPanelManager.Common;
                return;
            case EnumController.Rare.Uncommon:
                rarity_image.sprite = m_EditCardPanelManager.UnCommon;
                return;
            case EnumController.Rare.Rare:
                rarity_image.sprite = m_EditCardPanelManager.Rare;
                return;
            case EnumController.Rare.SuperRare:
                rarity_image.sprite = m_EditCardPanelManager.SuperRare;
                return;
            case EnumController.Rare.Legendary:
                rarity_image.sprite = m_EditCardPanelManager.Legendary;
                return;
            case EnumController.Rare.Epic:
                rarity_image.sprite = m_EditCardPanelManager.Epic;
                return;
            case EnumController.Rare.Enchanted:
                rarity_image.sprite = m_EditCardPanelManager.Enchanted;
                return;
            case EnumController.Rare.Iconic:
                rarity_image.sprite = m_EditCardPanelManager.Iconic;
                return;
            default:
                rarity_image.sprite = null;
                return;
        }
    }

    private void UpdateColor()
    {
        List<EnumController.Colors> list = c.GetColor();
        if (list.Count == 1)
        {
            switch (list[0])
            {
                case EnumController.Colors.Amber:
                    base1.color = new Color(220f / 255f, 180f / 255f, 0, 255);
                    base2.color = new Color(220f / 255f, 180f / 255f, 0, 255);
                    base1_forDual.color = new Color(1, 1, 1, 0);
                    base2_forDual.color = new Color(1, 1, 1, 0);
                    class_image.color = new Color(120f / 255f, 100f / 255f, 0, 255);
                    class_image_forDual.color = new Color(1, 1, 1, 0);
                    attack_image.color = new Color(255f, 250f / 255f, 180f / 255f, 255);
                    toughness_image.color = new Color(210f / 255f, 120f / 255f, 0, 255);
                    return;
                case EnumController.Colors.Amethyst:
                    base1.color = new Color(160f / 255f, 0, 185f / 255f, 255);
                    base2.color = new Color(160f / 255f, 0, 185f / 255f, 255);
                    base1_forDual.color = new Color(1, 1, 1, 0);
                    base2_forDual.color = new Color(1, 1, 1, 0);
                    class_image.color = new Color(20f / 255f, 0, 30f / 255f, 255);
                    class_image_forDual.color = new Color(1, 1, 1, 0);
                    attack_image.color = new Color(200f / 255f, 155f / 255f, 200f / 255f, 255);
                    toughness_image.color = new Color(80f / 255f, 25f / 255f, 100f / 255f, 255);
                    return;
                case EnumController.Colors.Emerald:
                    base1.color = new Color(0, 150f / 255f, 40f / 255f, 255);
                    base2.color = new Color(0, 150f / 255f, 40f / 255f, 255);
                    base1_forDual.color = new Color(1, 1, 1, 0);
                    base2_forDual.color = new Color(1, 1, 1, 0);
                    class_image.color = new Color(0, 60f / 255f, 25f / 255f, 255);
                    class_image_forDual.color = new Color(1, 1, 1, 0);
                    attack_image.color = new Color(170f / 255f, 230f / 255f, 205f / 255f, 255);
                    toughness_image.color = new Color(0, 80f / 255f, 10f / 255f, 255);
                    return;
                case EnumController.Colors.Sapphire:
                    base1.color = new Color(25f / 255f, 130f / 255f, 200f / 255f, 255);
                    base2.color = new Color(25f / 255f, 130f / 255f, 200f / 255f, 255);
                    base1_forDual.color = new Color(1, 1, 1, 0);
                    base2_forDual.color = new Color(1, 1, 1, 0);
                    class_image.color = new Color(30f / 255f, 30f / 255f, 90f / 255f, 255);
                    class_image_forDual.color = new Color(1, 1, 1, 0);
                    attack_image.color = new Color(220f / 255f, 240f / 255f, 255f / 255f, 255);
                    toughness_image.color = new Color(0, 25f / 255f, 140f / 255f, 255);
                    return;
                case EnumController.Colors.Steel:
                    base1.color = new Color(145f / 255f, 150f / 255f, 160f / 255f, 255);
                    base2.color = new Color(145f / 255f, 150f / 255f, 160f / 255f, 255);
                    base1_forDual.color = new Color(1, 1, 1, 0);
                    base2_forDual.color = new Color(1, 1, 1, 0);
                    class_image.color = new Color(90f / 255f, 90f / 255f, 90f / 255f, 255);
                    class_image_forDual.color = new Color(1, 1, 1, 0);
                    attack_image.color = new Color(210f / 255f, 210f / 255f, 210f / 255f, 255);
                    toughness_image.color = new Color(55f / 255f, 55f / 255f, 55f / 255f, 255);
                    return;
                case EnumController.Colors.Ruby:
                    base1.color = new Color(215f / 255f, 0, 40f / 255f, 255);
                    base2.color = new Color(215f / 255f, 0, 40f / 255f, 255);
                    base1_forDual.color = new Color(1, 1, 1, 0);
                    base2_forDual.color = new Color(1, 1, 1, 0);
                    class_image.color = new Color(45f / 255f, 0, 0, 255);
                    class_image_forDual.color = new Color(1, 1, 1, 0);
                    attack_image.color = new Color(255f / 255f, 135f / 255f, 140f / 255f, 255);
                    toughness_image.color = new Color(100f / 255f, 0, 15f / 255f, 255);
                    return;
            }
        }
        else
        {
            switch (list[0])
            {
                case EnumController.Colors.Amber:
                    base1_forDual.color = new Color(220f / 255f, 180f / 255f, 0, 255);
                    base2_forDual.color = new Color(220f / 255f, 180f / 255f, 0, 255);
                    class_image_forDual.color = new Color(120f / 255f, 100f / 255f, 0, 255);
                    break;
                case EnumController.Colors.Amethyst:
                    base1_forDual.color = new Color(160f / 255f, 0, 185f / 255f, 255);
                    base2_forDual.color = new Color(160f / 255f, 0, 185f / 255f, 255);
                    class_image_forDual.color = new Color(20f / 255f, 0, 30f / 255f, 255);
                    break;
                case EnumController.Colors.Emerald:
                    base1_forDual.color = new Color(0, 150f / 255f, 40f / 255f, 255);
                    base2_forDual.color = new Color(0, 150f / 255f, 40f / 255f, 255);
                    class_image_forDual.color = new Color(0, 60f / 255f, 25f / 255f, 255);
                    break;
                case EnumController.Colors.Sapphire:
                    base1_forDual.color = new Color(25f / 255f, 130f / 255f, 200f / 255f, 255);
                    base2_forDual.color = new Color(25f / 255f, 130f / 255f, 200f / 255f, 255);
                    class_image_forDual.color = new Color(30f / 255f, 30f / 255f, 90f / 255f, 255);
                    break;
                case EnumController.Colors.Steel:
                    base1_forDual.color = new Color(145f / 255f, 150f / 255f, 160f / 255f, 255);
                    base2_forDual.color = new Color(145f / 255f, 150f / 255f, 160f / 255f, 255);
                    class_image_forDual.color = new Color(90f / 255f, 90f / 255f, 90f / 255f, 255);
                    break;
                case EnumController.Colors.Ruby:
                    base1_forDual.color = new Color(215f / 255f, 0, 40f / 255f, 255);
                    base2_forDual.color = new Color(215f / 255f, 0, 40f / 255f, 255);
                    class_image_forDual.color = new Color(45f / 255f, 0, 0, 255);
                    break;
            }

            switch (list[1])
            {
                case EnumController.Colors.Amber:
                    base1.color = new Color(220f / 255f, 180f / 255f, 0, 255);
                    base2.color = new Color(220f / 255f, 180f / 255f, 0, 255);
                    class_image.color = new Color(120f / 255f, 100f / 255f, 0, 255);
                    attack_image.color = new Color(255f, 250f / 255f, 180f / 255f, 255);
                    toughness_image.color = new Color(210f / 255f, 120f / 255f, 0, 255);
                    return;
                case EnumController.Colors.Amethyst:
                    base1.color = new Color(160f / 255f, 0, 185f / 255f, 255);
                    base2.color = new Color(160f / 255f, 0, 185f / 255f, 255);
                    class_image.color = new Color(20f / 255f, 0, 30f / 255f, 255);
                    attack_image.color = new Color(200f / 255f, 155f / 255f, 200f / 255f, 255);
                    toughness_image.color = new Color(80f / 255f, 25f / 255f, 100f / 255f, 255);
                    return;
                case EnumController.Colors.Emerald:
                    base1.color = new Color(0, 150f / 255f, 40f / 255f, 255);
                    base2.color = new Color(0, 150f / 255f, 40f / 255f, 255);
                    class_image.color = new Color(0, 60f / 255f, 25f / 255f, 255);
                    attack_image.color = new Color(170f / 255f, 230f / 255f, 205f / 255f, 255);
                    toughness_image.color = new Color(0, 80f / 255f, 10f / 255f, 255);
                    return;
                case EnumController.Colors.Sapphire:
                    base1.color = new Color(25f / 255f, 130f / 255f, 200f / 255f, 255);
                    base2.color = new Color(25f / 255f, 130f / 255f, 200f / 255f, 255);
                    class_image.color = new Color(30f / 255f, 30f / 255f, 90f / 255f, 255);
                    attack_image.color = new Color(220f / 255f, 240f / 255f, 255f / 255f, 255);
                    toughness_image.color = new Color(0, 25f / 255f, 140f / 255f, 255);
                    return;
                case EnumController.Colors.Steel:
                    base1.color = new Color(145f / 255f, 150f / 255f, 160f / 255f, 255);
                    base2.color = new Color(145f / 255f, 150f / 255f, 160f / 255f, 255);
                    class_image.color = new Color(90f / 255f, 90f / 255f, 90f / 255f, 255);
                    attack_image.color = new Color(210f / 255f, 210f / 255f, 210f / 255f, 255);
                    toughness_image.color = new Color(55f / 255f, 55f / 255f, 55f / 255f, 255);
                    return;
                case EnumController.Colors.Ruby:
                    base1.color = new Color(215f / 255f, 0, 40f / 255f, 255);
                    base2.color = new Color(215f / 255f, 0, 40f / 255f, 255);
                    class_image.color = new Color(45f / 255f, 0, 0, 255);
                    attack_image.color = new Color(255f / 255f, 135f / 255f, 140f / 255f, 255);
                    toughness_image.color = new Color(100f / 255f, 0, 15f / 255f, 255);
                    return;
            }
        }
    }

    public void UpdateColor2()
    {
        if (c.GetType() == EnumController.Type.Character || c.GetType() == EnumController.Type.Location)
        {
            return;
        }

        List<EnumController.Colors> list = c.GetColor();
        switch (list[0])
        {
            case EnumController.Colors.Amber:
                attack_image.color = new Color(255f, 250f / 255f, 180f / 255f, 0);
                toughness_image.color = new Color(210f / 255f, 120f / 255f, 0, 0);
                return;
            case EnumController.Colors.Amethyst:
                attack_image.color = new Color(200f / 255f, 155f / 255f, 200f / 255f, 0);
                toughness_image.color = new Color(80f / 255f, 25f / 255f, 100f / 255f, 0);
                return;
            case EnumController.Colors.Emerald:
                attack_image.color = new Color(170f / 255f, 230f / 255f, 205f / 255f, 0);
                toughness_image.color = new Color(0, 80f / 255f, 10f / 255f, 0);
                return;
            case EnumController.Colors.Sapphire:
                attack_image.color = new Color(220f / 255f, 240f / 255f, 255f / 255f, 0);
                toughness_image.color = new Color(0, 25f / 255f, 140f / 255f, 0);
                return;
            case EnumController.Colors.Steel:
                attack_image.color = new Color(210f / 255f, 210f / 255f, 210f / 255f, 0);
                toughness_image.color = new Color(55f / 255f, 55f / 255f, 55f / 255f, 0);
                return;
            case EnumController.Colors.Ruby:
                attack_image.color = new Color(255f / 255f, 135f / 255f, 140f / 255f, 0);
                toughness_image.color = new Color(100f / 255f, 0, 15f / 255f, 0);
                return;
        }
    }

    public void UpdateImage(float magnification_x, float magnification_y)
    {
        Parent.sizeDelta = new Vector2(Parent.sizeDelta.x * magnification_x, Parent.sizeDelta.y * magnification_y);
        float magnification = magnification_x;
        if (magnification_x > magnification_y)
        {
            magnification = magnification_y;
        }
        parent.sizeDelta = new Vector2(parent.sizeDelta.x * magnification, parent.sizeDelta.y * magnification);
        Button_Header.sizeDelta = new Vector2(Button_Header.sizeDelta.x * magnification, Button_Header.sizeDelta.y * magnification);
        Button_Favorite.sizeDelta = new Vector2(Button_Favorite.sizeDelta.x * magnification, Button_Favorite.sizeDelta.y * magnification);
        Button_Close.sizeDelta = new Vector2(Button_Close.sizeDelta.x * magnification, Button_Close.sizeDelta.y * magnification);
        parent_card.sizeDelta = new Vector2(parent_card.sizeDelta.x * magnification, parent_card.sizeDelta.y * magnification);
        parent_card_upper.sizeDelta = new Vector2(parent_card_upper.sizeDelta.x * magnification, parent_card_upper.sizeDelta.y * magnification);
        parent_card_upper_upper_image.sizeDelta = new Vector2(parent_card_upper_upper_image.sizeDelta.x * magnification, parent_card_upper_upper_image.sizeDelta.y * magnification);
        parent_card_upper_upper_explanation.sizeDelta = new Vector2(parent_card_upper_upper_explanation.sizeDelta.x * magnification, parent_card_upper_upper_explanation.sizeDelta.y * magnification);
        parent_card_upper_upper_explanation_costheader.sizeDelta = new Vector2(parent_card_upper_upper_explanation_costheader.sizeDelta.x * magnification, parent_card_upper_upper_explanation_costheader.sizeDelta.y * magnification);
        parent_card_upper_upper_explanation_costheader_cost.sizeDelta = new Vector2(parent_card_upper_upper_explanation_costheader_cost.sizeDelta.x * magnification, parent_card_upper_upper_explanation_costheader_cost.sizeDelta.y * magnification);
        parent_card_upper_upper_explanation_cardText.sizeDelta = new Vector2(parent_card_upper_upper_explanation_cardText.sizeDelta.x * magnification, parent_card_upper_upper_explanation_cardText.sizeDelta.y * magnification);
        parent_card_upper_upper_explanation_cardText_text.sizeDelta = new Vector2(parent_card_upper_upper_explanation_cardText_text.sizeDelta.x * magnification, parent_card_upper_upper_explanation_cardText_text.sizeDelta.y * magnification);
        parent_card_upper_upper_explanation_cardText_forDual.sizeDelta = new Vector2(parent_card_upper_upper_explanation_cardText_forDual.sizeDelta.x * magnification, parent_card_upper_upper_explanation_cardText_forDual.sizeDelta.y * magnification);
        parent_card_upper_upper_explanation_cardText2.sizeDelta = new Vector2(parent_card_upper_upper_explanation_cardText2.sizeDelta.x * magnification, parent_card_upper_upper_explanation_cardText2.sizeDelta.y * magnification);
        parent_card_upper_upper_explanation_cardText2_cardName2.sizeDelta = new Vector2(parent_card_upper_upper_explanation_cardText2_cardName2.sizeDelta.x * magnification, parent_card_upper_upper_explanation_cardText2_cardName2.sizeDelta.y * magnification);
        parent_card_upper_upper_explanation_cardText2_cardName2_text.sizeDelta = new Vector2(parent_card_upper_upper_explanation_cardText2_cardName2_text.sizeDelta.x * magnification, parent_card_upper_upper_explanation_cardText2_cardName2_text.sizeDelta.y * magnification);
        parent_card_upper_upper_explanation_cardText2_cardName2_forDual.sizeDelta = new Vector2(parent_card_upper_upper_explanation_cardText2_cardName2_forDual.sizeDelta.x * magnification, parent_card_upper_upper_explanation_cardText2_cardName2_forDual.sizeDelta.y * magnification);
        parent_card_upper_upper_explanation_cardText2_cardName2_space.sizeDelta = new Vector2(parent_card_upper_upper_explanation_cardText2_cardName2_space.sizeDelta.x * magnification, parent_card_upper_upper_explanation_cardText2_cardName2_space.sizeDelta.y * magnification);
        parent_card_upper_upper_explanation_cardText2_cardName2_expantion.sizeDelta = new Vector2(parent_card_upper_upper_explanation_cardText2_cardName2_expantion.sizeDelta.x * magnification, parent_card_upper_upper_explanation_cardText2_cardName2_expantion.sizeDelta.y * magnification);
        parent_card_upper_upper_explanation_cardText2_cardName2_space2.sizeDelta = new Vector2(parent_card_upper_upper_explanation_cardText2_cardName2_space2.sizeDelta.x * magnification, parent_card_upper_upper_explanation_cardText2_cardName2_space2.sizeDelta.y * magnification);
        parent_card_upper_upper_explanation_cardText2_cardName2_title.sizeDelta = new Vector2(parent_card_upper_upper_explanation_cardText2_cardName2_title.sizeDelta.x * magnification, parent_card_upper_upper_explanation_cardText2_cardName2_title.sizeDelta.y * magnification);
        parent_card_upper_upper_explanation_cardText2_right.sizeDelta = new Vector2(parent_card_upper_upper_explanation_cardText2_right.sizeDelta.x * magnification, parent_card_upper_upper_explanation_cardText2_right.sizeDelta.y * magnification);
        parent_card_upper_upper_explanation_cardText2_right_status.sizeDelta = new Vector2(parent_card_upper_upper_explanation_cardText2_right_status.sizeDelta.x * magnification, parent_card_upper_upper_explanation_cardText2_right_status.sizeDelta.y * magnification);
        parent_card_upper_upper_explanation_cardText2_right_status_status.sizeDelta = new Vector2(parent_card_upper_upper_explanation_cardText2_right_status_status.sizeDelta.x * magnification, parent_card_upper_upper_explanation_cardText2_right_status_status.sizeDelta.y * magnification);
        parent_card_upper_upper_explanation_cardText2_right_status_status_attack.sizeDelta = new Vector2(parent_card_upper_upper_explanation_cardText2_right_status_status_attack.sizeDelta.x * magnification, parent_card_upper_upper_explanation_cardText2_right_status_status_attack.sizeDelta.y * magnification);
        parent_card_upper_upper_explanation_cardText2_right_status_status_attack_text.sizeDelta = new Vector2(parent_card_upper_upper_explanation_cardText2_right_status_status_attack_text.sizeDelta.x * magnification, parent_card_upper_upper_explanation_cardText2_right_status_status_attack_text.sizeDelta.y * magnification);
        parent_card_upper_upper_explanation_cardText2_right_status_status_toughness.sizeDelta = new Vector2(parent_card_upper_upper_explanation_cardText2_right_status_status_toughness.sizeDelta.x * magnification, parent_card_upper_upper_explanation_cardText2_right_status_status_toughness.sizeDelta.y * magnification);
        parent_card_upper_upper_explanation_cardText2_right_status_status_toughness_text.sizeDelta = new Vector2(parent_card_upper_upper_explanation_cardText2_right_status_status_toughness_text.sizeDelta.x * magnification, parent_card_upper_upper_explanation_cardText2_right_status_status_toughness_text.sizeDelta.y * magnification);
        parent_card_upper_upper_explanation_cardText2_right_status_lores.sizeDelta = new Vector2(parent_card_upper_upper_explanation_cardText2_right_status_lores.sizeDelta.x * magnification, parent_card_upper_upper_explanation_cardText2_right_status_lores.sizeDelta.y * magnification);
        parent_card_upper_upper_explanation_cardText2_right_status_lores_lores.sizeDelta = new Vector2(parent_card_upper_upper_explanation_cardText2_right_status_lores_lores.sizeDelta.x * magnification, parent_card_upper_upper_explanation_cardText2_right_status_lores_lores.sizeDelta.y * magnification);
        parent_card_upper_upper_explanation_cardText2_right_status_lores_lores_lores.sizeDelta = new Vector2(parent_card_upper_upper_explanation_cardText2_right_status_lores_lores_lores.sizeDelta.x * magnification, parent_card_upper_upper_explanation_cardText2_right_status_lores_lores_lores.sizeDelta.y * magnification);
        parent_card_upper_class.sizeDelta = new Vector2(parent_card_upper_class.sizeDelta.x * magnification, parent_card_upper_class.sizeDelta.y * magnification);
        parent_card_upper_class_forDual.sizeDelta = new Vector2(parent_card_upper_class_forDual.sizeDelta.x * magnification, parent_card_upper_class_forDual.sizeDelta.y * magnification);
        parent_card_upper_class_text.sizeDelta = new Vector2(parent_card_upper_class_text.sizeDelta.x * magnification, parent_card_upper_class_text.sizeDelta.y * magnification);
        parent_card_upper_rare.sizeDelta = new Vector2(parent_card_upper_rare.sizeDelta.x * magnification, parent_card_upper_rare.sizeDelta.y * magnification);
        parent_card_upper_rare_image.sizeDelta = new Vector2(parent_card_upper_rare_image.sizeDelta.x * magnification, parent_card_upper_rare_image.sizeDelta.y * magnification);
        parent_card_lower.sizeDelta = new Vector2(parent_card_lower.sizeDelta.x * magnification, parent_card_lower.sizeDelta.y * magnification);
        parent_card_lower_scrollView.sizeDelta = new Vector2(parent_card_lower_scrollView.sizeDelta.x * magnification, parent_card_lower_scrollView.sizeDelta.y * magnification);
        parent_card_lower_scrollView_content.sizeDelta = new Vector2(parent_card_lower_scrollView_content.sizeDelta.x * magnification, parent_card_lower_scrollView_content.sizeDelta.y * magnification);
        parent_card_lower_scrollView_content_text.sizeDelta = new Vector2(parent_card_lower_scrollView_content_text.sizeDelta.x * magnification, parent_card_lower_scrollView_content_text.sizeDelta.y * magnification);

        Vector2 left_position = new Vector2(0, 1);
        Vector2 right_position = new Vector2(1, 0);
        parent_card_upper_upper_explanation_costheader_cost.anchorMin = left_position;
        parent_card_upper_upper_explanation_costheader_cost.anchorMax = left_position;
        parent_card_upper_upper_explanation_costheader_cost.pivot = left_position;
        parent_card_upper_upper_explanation_costheader_cost.anchoredPosition = Vector2.zero;

        parent_card_upper_upper_explanation_cardText.anchorMin = left_position;
        parent_card_upper_upper_explanation_cardText.anchorMax = left_position;
        parent_card_upper_upper_explanation_cardText.pivot = left_position;
        parent_card_upper_upper_explanation_cardText.anchoredPosition = Vector2.zero;

        parent_card_upper_upper_explanation_cardText2.anchorMin = left_position;
        parent_card_upper_upper_explanation_cardText2.anchorMax = left_position;
        parent_card_upper_upper_explanation_cardText2.pivot = left_position;
        parent_card_upper_upper_explanation_cardText2.anchoredPosition = Vector2.zero;

        parent_card_upper_upper_explanation_cardText2_cardName2.anchorMin = left_position;
        parent_card_upper_upper_explanation_cardText2_cardName2.anchorMax = left_position;
        parent_card_upper_upper_explanation_cardText2_cardName2.pivot = left_position;
        parent_card_upper_upper_explanation_cardText2_cardName2.anchoredPosition = Vector2.zero;

        parent_card_upper_upper_explanation_cardText2_right.anchorMin = right_position;
        parent_card_upper_upper_explanation_cardText2_right.anchorMax = right_position;
        parent_card_upper_upper_explanation_cardText2_right.pivot = right_position;
        parent_card_upper_upper_explanation_cardText2_right.anchoredPosition = Vector2.zero;

        t_cost.fontSize = (int)(t_cost.fontSize * magnification);
        t_cardName.fontSize = (int)(t_cardName.fontSize * magnification);
        t_cardName2.fontSize = (int)(t_cardName2.fontSize * magnification);
        t_expantion.fontSize = (int)(t_expantion.fontSize * magnification);
        t_title.fontSize = (int)(t_title.fontSize * magnification);
        t_attack.fontSize = (int)(t_attack.fontSize * magnification);
        t_toughness.fontSize = (int)(t_toughness.fontSize * magnification);
        t_lores.fontSize = (int)(t_lores.fontSize * magnification);
        t_class.fontSize = (int)(t_class.fontSize * magnification);
        cardText.fontSize = (int)(cardText.fontSize * magnification);
    }
}
