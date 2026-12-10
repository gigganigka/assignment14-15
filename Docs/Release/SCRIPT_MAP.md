# Script map / карта кода

## Реклама
`ReleaseAds.Start` → UMP Update → требуемая форма → CanRequestAds → MobileAds.Initialize → загрузка Rewarded/Interstitial/Banner.

`MobileGameUI` → кнопка rewarded → `ReleaseAds.ShowReward` → native Show(reward) → `ReleaseAdPolicy.EarnReward` → закрытие/settle → `ReviveAfterReward` → `Health.ReviveOneLife` → `RunFlow.SaveCurrent`.

Закрытие без earned callback не устанавливает кредит. `Finish` выдаёт накопленный кредит один раз. Повторные/поздние callbacks не дают новую жизнь.

`RunFlow.Complete` → `RunProgress.Complete` сохраняет новое состояние → `ReleaseAds.BetweenLevels` проверяет общий 180-секундный интервал → после закрытия загружает следующую сцену. Баннер создаётся только в mainmenu/win и уничтожается при входе в уровень.

В Editor применяется `ReleaseAdsSimulation`, без вызовов GMA/UMP. Canvas работает с тем же сенсорным EventSystem через Unity Remote. В Windows/Web Player реклама отключена. Native callbacks ставятся в потокобезопасную очередь и исполняются в Unity Update.

## Сохранения и возрождение
`SaveData.rewardedReviveUsed` не допускает повторного бонуса. `RunProgress.Prepare` очищает флаг для новой попытки/уровня. `PlayerController.SafePosition` обновляется на земле. `Health.ReviveOneLife` сбрасывает dead, восстанавливает 1 HP, позицию, ввод и неуязвимость. `DataLevelController.EnsureReviveTime` предотвращает немедленную повторную смерть от нулевого таймера.

## Пул
`PlayerShooter.Start` создаёт `ProjectilePool`, прогревает 24 объекта. `TryFire` берёт пулю через Get; OnEnable сбрасывает lifetime/released; попадание и таймер вызывают `Projectile.Despawn`, который возвращает объект через Release. Вне пула действует базовый Instantiate/Destroy для сопоставимого замера. Max inactive size: 128; pool не является жёстким пределом активных пуль.

## Языки
`ReleaseLanguage` загружает UTF-8 JSON. `ReleaseLocalizedLabel` сохраняет исходную английскую строку, переводит её при изменении текста или языка. Точные ключи покрывают статический UI; форматные шаблоны — HP/score/таймер/состояния. Язык хранится в PlayerPrefs. Runtime TMP font создаётся из встроенного Open Sans с казахскими глифами. Старый JSON прогресса остаётся совместимым.

## Файлы данных
`Assets/Resources/Release/UIStrings.json`, `PrivacyUrl.txt`, `CoinboundUI.ttf`.
`Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset` содержит только demo App ID.
`Packages/com.google.ads.mobile` и `Packages/com.unity.external-dependency-manager` — встроенные официальные пакеты с лицензиями.
