using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// PlayerState - Quản lý các chỉ số sinh tồn của nhân vật: Máu (Health), Thức ăn/Năng lượng (Calories), Nước uống (Hydration).
/// Theo đúng thiết kế từ Mike's Code 3D Survival Game Tutorial (Lab 5 - Episode 10).
/// </summary>
public class PlayerState : MonoBehaviour
{
    public static PlayerState Instance { get; set; }

    [Header("=== Health (Máu) ===")]
    public float currentHealth;
    public float maxHealth = 100f;

    [Header("=== Calories (Thức ăn / Năng lượng) ===")]
    public float currentCalories;
    public float maxCalories = 2000f;
    public float distanceTravelled = 0f;
    private Vector3 lastPosition;
    public GameObject playerBody;

    [Header("=== Hydration (Nước uống) ===")]
    public float currentHydrationPercent;
    public float maxHydrationPercent = 100f;
    public bool isHydrationActive = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    private void Start()
    {
        currentHealth = maxHealth;
        currentCalories = 1800f; // Khởi tạo 1800/2000 để người chơi có thể ăn thử đồ ăn và thấy tăng ngay
        currentHydrationPercent = 98f; // Khởi tạo 98% giống trong hình minh họa Lab 5

        if (playerBody == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) playerBody = p;
            else playerBody = gameObject;
        }

        if (playerBody != null)
        {
            lastPosition = playerBody.transform.position;
        }

        EnsureStudentInfoUI();
        StartCoroutine(decreaseHydration());
    }

    private void EnsureStudentInfoUI()
    {
        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        if (canvas == null) return;

        Transform existing = canvas.transform.Find("Student_Identity_UI");
        if (existing != null)
        {
            existing.gameObject.SetActive(true);
            return;
        }

        GameObject studentPanel = new GameObject("Student_Identity_UI");
        studentPanel.transform.SetParent(canvas.transform, false);
        RectTransform rt = studentPanel.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -18f);
        rt.sizeDelta = new Vector2(480f, 44f);

        Image bg = studentPanel.AddComponent<Image>();
        bg.color = new Color(0.06f, 0.10f, 0.16f, 0.90f);
        bg.raycastTarget = false;

        Outline outline = studentPanel.AddComponent<Outline>();
        outline.effectColor = new Color(0.96f, 0.78f, 0.20f, 0.95f);
        outline.effectDistance = new Vector2(1.5f, -1.5f);

        GameObject txtObj = new GameObject("StudentNameMSSV_Text");
        txtObj.transform.SetParent(studentPanel.transform, false);
        RectTransform tRt = txtObj.AddComponent<RectTransform>();
        tRt.anchorMin = Vector2.zero;
        tRt.anchorMax = Vector2.one;
        tRt.offsetMin = new Vector2(10f, 2f);
        tRt.offsetMax = new Vector2(-10f, -2f);

        Text txt = txtObj.AddComponent<Text>();
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = 16;
        txt.fontStyle = FontStyle.Bold;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = new Color(1.0f, 0.94f, 0.45f);
        txt.text = "Họ và tên: Nguyễn Nhất Minh  -  MSSV: 2312690";
        txt.raycastTarget = false;

        Shadow sh = txtObj.AddComponent<Shadow>();
        sh.effectColor = Color.black;
        sh.effectDistance = new Vector2(1.2f, -1.2f);
    }

    private IEnumerator decreaseHydration()
    {
        while (isHydrationActive)
        {
            yield return new WaitForSeconds(10f);
            if (currentHydrationPercent > 0f)
            {
                currentHydrationPercent = Mathf.Max(0f, currentHydrationPercent - 1f);
            }
        }
    }

    private void Update()
    {
        if (playerBody != null)
        {
            distanceTravelled += Vector3.Distance(playerBody.transform.position, lastPosition);
            lastPosition = playerBody.transform.position;

            // Cứ di chuyển 5 mét thì giảm 1 Calorie
            if (distanceTravelled >= 5f)
            {
                distanceTravelled = 0f;
                if (currentCalories > 0f)
                {
                    currentCalories = Mathf.Max(0f, currentCalories - 1f);
                }
            }
        }

        // Phím tắt test giảm máu [N] trong video 10 của Mike's Code
        if (Input.GetKeyDown(KeyCode.N))
        {
            currentHealth = Mathf.Max(0f, currentHealth - 10f);
        }
    }

    public void setHealth(float newHealth)
    {
        currentHealth = Mathf.Clamp(newHealth, 0f, maxHealth);
    }

    public void setCalories(float newCalories)
    {
        currentCalories = Mathf.Clamp(newCalories, 0f, maxCalories);
    }

    public void setHydration(float newHydration)
    {
        currentHydrationPercent = Mathf.Clamp(newHydration, 0f, maxHydrationPercent);
    }
}
