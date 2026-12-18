using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ボタンの光と普通の表示を切り替える
/// </summary>
public class ButtonLight : MonoBehaviour
{
    // setting values: (ex)[SerializeField]
    #region Config
    [Header("表示の切り替え先")]
    [SerializeField] private GameObject lightOn;
    [SerializeField] private GameObject lightOff;

    [Header("動作")]
    [SerializeField] private bool alwaysShowOff = true;
    [SerializeField] private bool offOnClick = true;
    [SerializeField] private bool startGlow = false;
    #endregion

    // member values
    #region State
    private Button button;
    private bool isGlowing;
    #endregion


    // (ex) get,set
    #region Properties
    public bool IsGlowing
    {
        get { return isGlowing; }
    }
    #endregion

    // default method
    #region Unity Lifecycle
    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        if (button != null & offOnClick) 
        {
            button.onClick.AddListener(OnClicked);
        }
    }

    private void OnDisable()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(OnClicked);
        }
    }

    private void Start()
    {
        SetGlow(startGlow);
    }

    private void Update()
    {
        
    }
    #endregion

    #region Public Methods
    //trueなら光る,falseなら普通
    public void SetGlow(bool glow)
    {
        isGlowing = glow;

        if (lightOn != null)
        {
            lightOn.SetActive(glow);
        }

        if (lightOff != null)
        {
            lightOff.SetActive(alwaysShowOff || !glow);
        }
    }
    #endregion

    #region Private Methods
    //ボタンが押された
    private void OnClicked()
    {
        SetGlow(false);
    }
    #endregion
}
