using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AlmanacController : MonoBehaviour
{
    [System.Serializable]
    public class CharacterDetails
    {
        public string characterName;
        public string country;
        public string debut;
        [TextArea(3, 5)]
        public string description;
        public Sprite characterImage;
    }

    [Header("UI References")]
    public GameObject detailPanel;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI countryText;
    public TextMeshProUGUI debutText;
    public TextMeshProUGUI descriptionText;
    public Image characterImageDisplay;

    [Header("Character Data")]
    public CharacterDetails[] characters;

    void Start()
    {
        // Hide detail panel on start
        if (detailPanel != null)
            detailPanel.SetActive(false);
    }

    public void ShowCharacterDetails(int characterIndex)
    {
        if (characterIndex < 0 || characterIndex >= characters.Length)
            return;

        // Update UI with character data
        nameText.text = characters[characterIndex].characterName;
        countryText.text = "Country: " + characters[characterIndex].country;
        debutText.text = "First Appearance: " + characters[characterIndex].debut;
        descriptionText.text = characters[characterIndex].description;
        characterImageDisplay.sprite = characters[characterIndex].characterImage;

        // Show the panel
        detailPanel.SetActive(true);
    }

    public void HideCharacterDetails()
    {
        detailPanel.SetActive(false);
    }
}