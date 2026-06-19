using System;
using FlightDreamer.Core;
using UnityEngine;

namespace FlightDreamer.UI
{
    public class MainPageController : MonoBehaviour
    {
        [SerializeField] private GamePage startPage = GamePage.Home;
        [SerializeField] private GameObject homePage;
        [SerializeField] private GameObject flightPage;
        [SerializeField] private GameObject buildPage;
        [SerializeField] private GameObject shopPage;

        public static event Action<GamePage> PageChanged;
        public static GamePage ActivePage { get; private set; } = GamePage.Home;

        public GamePage CurrentPage { get; private set; }

        private void Start()
        {
            ShowPage(startPage);
        }

        public void Configure(
            GameObject newHomePage,
            GameObject newFlightPage,
            GameObject newBuildPage,
            GameObject newShopPage)
        {
            homePage = newHomePage;
            flightPage = newFlightPage;
            buildPage = newBuildPage;
            shopPage = newShopPage;

            ShowPage(startPage);
        }

        public void ShowHome()
        {
            ShowPage(GamePage.Home);
        }

        public void ShowFlight()
        {
            ShowPage(GamePage.Flight);
        }

        public void ShowBuild()
        {
            ShowPage(GamePage.Build);
        }

        public void ShowShop()
        {
            ShowPage(GamePage.Shop);
        }

        public void ShowPage(GamePage page)
        {
            CurrentPage = page;
            ActivePage = page;

            SetPageActive(homePage, page == GamePage.Home);
            SetPageActive(flightPage, page == GamePage.Flight);
            SetPageActive(buildPage, page == GamePage.Build);
            SetPageActive(shopPage, page == GamePage.Shop);

            PageChanged?.Invoke(page);
        }

        private static void SetPageActive(GameObject pageObject, bool active)
        {
            if (pageObject == null)
            {
                return;
            }

            pageObject.SetActive(active);
        }
    }
}
