# LiqPay Sandbox Testing Guide

## Тестова Картка для LiqPay Sandbox

LiqPay sandbox mode дозволяє тестувати платежі без реальних грошей.

### Тестові Дані Картки

**Номер картки:** `4242424242424242`  
**Термін дії:** Будь-яка майбутня дата (наприклад, 12/25)  
**CVV:** Будь-які 3 цифри (наприклад, 123)  
**Ім'я власника:** Будь-яке ім'я

### Альтернативні Тестові Картки

- **Успішний платіж:** `4242424242424242`
- **Відхилення платежу:** `4000000000000002`
- **Недостатньо коштів:** `4000000000009995`

## Як Тестувати Donation Flow

### Крок 1: Створити Пожертву

1. Відкрийте сторінку збору
2. Натисніть кнопку "Donate" / "Пожертвувати"
3. Заповніть форму:
   - Оберіть суму (або використайте швидкий вибір: 100, 500, 1000, 5000)
   - Вкажіть email (якщо не залогінені)
   - Натисніть "Donate"

### Крок 2: LiqPay Checkout

Відкриється нове вікно з формою LiqPay. Введіть тестові дані картки:

```
Card: 4242424242424242
Expiry: 12/25
CVV: 123
```

### Крок 3: Callback Simulation (Локальне Тестування)

Оскільки LiqPay не може досягнути локального backend через callback URL, потрібно **вручну симулювати callback**.

#### Опція A: Використати Postman/Thunder Client

**Endpoint:** `POST http://localhost:5153/api/liqpay/callback`

**Headers:**

```
Content-Type: application/x-www-form-urlencoded
```

**Body (x-www-form-urlencoded):**

```
data=<base64_encoded_payment_data>
signature=<signature>
```

#### Опція B: Перевірити в Database

1. Після "оплати" в sandbox, перевірте базу даних:

```sql
SELECT * FROM donations ORDER BY created_at DESC LIMIT 5;
```

2. Якщо donation не з'явилась, це нормально для локального тестування
3. Можна створити donation record вручну для тестування

### Крок 4: Перевірка Результату

Після успішного callback:

- ✅ Donation з'являється в базі даних
- ✅ Campaign currentAmount оновлюється
- ✅ Raffle participants створюються (якщо застосовано)
- ✅ SignalR notification надсилається

## Production Setup

Для production environment з реальним HTTPS:

1. **Оновити CallbackUrl** в `appsettings.json`:

```json
"CallbackUrl": "https://yourdomain.com/api/liqpay/callback"
```

2. **Встановити справжні LiqPay ключі** (не sandbox):

```json
"PublicKey": "your_real_public_key",
"PrivateKey": "your_real_private_key",
"Sandbox": false
```

3. **Використати справжню картку** для тестування

## Troubleshooting

### Проблема: LiqPay форма не відкривається

**Рішення:**

- Перевірте browser console на помилки
- Переконайтесь що `DonationService.createPayment()` повертає правильні дані
- Перевірте що `form.checkoutUrl` валідний

### Проблема: Callback не спрацьовує

**Рішення:**

- Для локального тестування використайте ручну симуляцію
- Або налаштуйте ngrok: `ngrok http 5153`
- Оновіть CallbackUrl на ngrok URL

### Проблема: Signature validation fails

**Рішення:**

- Переконайтесь що `PrivateKey` правильний
- Перевірте що data і signature декодуються правильно
- Логуйте decoded payload для debugging

## Database Queries для Перевірки

```sql
-- Перевірити donations
SELECT * FROM donations WHERE campaign_id = '<campaign_id>';

-- Перевірити raffle participants
SELECT * FROM raffle_participants WHERE campaign_id = '<campaign_id>';

-- Перевірити campaign progress
SELECT id, title, current_amount, target_amount
FROM campaigns WHERE id = '<campaign_id>';
```

## Next Steps

Після тестування donations:

1. Створіть campaign з raffle prizes
2. Зробіть кілька donations з різними amounts
3. Закрийте campaign
4. Перевірте raffle winners
5. Протестуйте notifications
