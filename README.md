---

# 🐰 RabbitMQ Pub/Sub with .NET Core (Async)

[🇹🇷 Türkçe İçerik İçin Aşağıya Kaydırın (Scroll down for Turkish)]

---

## 🇬🇧 English Description

This project demonstrates a **modern, fully asynchronous** implementation of the **Publisher/Subscriber** pattern using **RabbitMQ (CloudAMQP)** and **.NET Core**. It utilizes the latest asynchronous features of the RabbitMQ Client library.

### 🚀 Key Features

* **Asynchronous Implementation:** Uses `AsyncEventingBasicConsumer`, `BasicPublishAsync`, and `BasicAckAsync` for non-blocking I/O operations.
* **CloudAMQP Integration:** Connects to a managed RabbitMQ instance using connection strings from `appsettings.json`.
* **Configuration Management:** Uses `Microsoft.Extensions.Configuration` to read settings safely.
* **Quality of Service (QoS):** Uses `BasicQosAsync` (Prefetch Count = 1) to process messages one by one (Fair Dispatch).
* **Manual Acknowledgement (Ack):** Messages are acknowledged only after the simulated work (`Task.Delay`) is completed.

### 🛠 Prerequisites

* [.NET SDK](https://dotnet.microsoft.com/download) (6.0 or later)
* A CloudAMQP account (or any RabbitMQ instance).

### ⚙️ Configuration (Important!)

Since sensitive information (Connection Strings) is not committed to GitHub, **you must create the configuration file manually** after cloning the repo.

1. Create a file named `appsettings.json` in the root directory of your project (same level as `.csproj`).
2. Paste the following JSON and replace `"test@test"` with your **CloudAMQP URL**:

```json
{
    "ConnectionStrings": {
        "RabbitMQ": "test@test"
    }
}

```

> **Note:** Ensure that the `appsettings.json` file property **"Copy to Output Directory"** is set to `Copy if newer` or `Always`.

### 💻 Implementation Highlights

#### 1. Publisher (Async)

Publishing messages asynchronously prevents thread blocking:

```csharp
var messageBody = Encoding.UTF8.GetBytes(input);
await channel.BasicPublishAsync(
    exchange: string.Empty,
    routingKey: "hello-queue",
    body: messageBody
);

```

#### 2. Subscriber (Async & QoS)

The subscriber processes one message at a time (Prefetch: 1) and simulates work before sending an acknowledgement:

```csharp
// QoS: Accept only 1 unacknowledged message at a time
await channel.BasicQosAsync(0, 1, false);

var consumer = new AsyncEventingBasicConsumer(channel);

consumer.ReceivedAsync += async (model, ea) =>
{
    var message = Encoding.UTF8.GetString(ea.Body.ToArray());
    Console.WriteLine($" [x] Received {message}");

    // Simulate heavy work (2 seconds)
    await Task.Delay(2000);

    // Acknowledge the message (remove from queue)
    await channel.BasicAckAsync(ea.DeliveryTag, false);
};

await channel.BasicConsumeAsync(queue: "hello-queue", autoAck: false, consumer: consumer);

```

### ▶️ How to Run

1. **Configure:** Make sure you created `appsettings.json` as described above.
2. **Run Subscriber:**
```bash
cd ../RabbitMqStarterProject.Subscriber
dotnet run

```


3. **Run Publisher:**
```bash
cd ../RabbitMqStarterProject.Publisher
dotnet run

```



---

<a name="-rabbitmq-pubsub---net-core-tr"></a>

## 🇹🇷 RabbitMQ Pub/Sub - .NET Core (TR)

Bu proje, **RabbitMQ (CloudAMQP)** ve **.NET Core** kullanılarak geliştirilmiş, **tamamen asenkron (Asynchronous)** çalışan modern bir **Publisher/Subscriber** uygulamasıdır. RabbitMQ Client kütüphanesinin en güncel asenkron metotlarını kullanır.

### 🚀 Özellikler

* **Asenkron Mimari:** `AsyncEventingBasicConsumer`, `BasicPublishAsync` ve `BasicAckAsync` gibi metotlar kullanılarak I/O işlemlerinde bloklama yapılmaz.
* **CloudAMQP Entegrasyonu:** Uzak sunucudaki RabbitMQ servisine `appsettings.json` üzerinden güvenli bağlantı.
* **Konfigürasyon Yönetimi:** Bağlantı adresleri kod içerisine gömülmez, JSON dosyasından okunur.
* **Prefetch Count (QoS):** Tüketici (Subscriber) aynı anda sadece **1 mesaj** işler (`BasicQosAsync`). Bu, adil dağıtım (Fair Dispatch) sağlar.
* **Manuel Onay (Manual Ack):** Mesajlar, simüle edilen iş (`Task.Delay`) tamamlandıktan sonra kuyruktan silinir.

### 🛠 Gereksinimler

* [.NET SDK](https://dotnet.microsoft.com/download) (6.0 veya üzeri)
* CloudAMQP hesabı (veya herhangi bir RabbitMQ sunucusu).

### ⚙️ Yapılandırma (Önemli!)

Güvenlik nedeniyle bağlantı bilgileri (Connection String) GitHub'a yüklenmemiştir. Projeyi indirdikten sonra bu ayarı **manuel olarak** yapmanız gerekir.

1. Proje klasöründe (`.csproj` dosyasının yanında) `appsettings.json` adında bir dosya oluşturun.
2. Aşağıdaki içeriği dosyaya yapıştırın ve `"test@test"` kısmını **kendi CloudAMQP adresinizle** değiştirin:

```json
{
    "ConnectionStrings": {
        "RabbitMQ": "test@test"
    }
}

```

> **Not:** `appsettings.json` dosyasının özelliklerinden **"Çıktı dizinine kopyala" (Copy to Output Directory)** seçeneğinin `Daha yeniyse kopyala` (Copy if newer) olarak seçildiğinden emin olun.

### 💻 Kod Detayları

#### 1. Publisher (Asenkron)

Mesajlar kuyruğa asenkron olarak iletilir:

```csharp
var messageBody = Encoding.UTF8.GetBytes(input);
await channel.BasicPublishAsync(
    exchange: string.Empty,
    routingKey: "hello-queue",
    body: messageBody
);

```

#### 2. Subscriber (Asenkron & QoS)

Subscriber aynı anda tek bir mesajı alır, işler ve onaylar:

```csharp
// QoS: Aynı anda işlenmek üzere sadece 1 mesaj al
await channel.BasicQosAsync(0, 1, false);

var consumer = new AsyncEventingBasicConsumer(channel);

consumer.ReceivedAsync += async (model, ea) =>
{
    var message = Encoding.UTF8.GetString(ea.Body.ToArray());
    Console.WriteLine($" [x] Gelen Veri: {message}");

    // İşlem simülasyonu (2 saniye bekle)
    await Task.Delay(2000);

    // İşlem başarılı, kuyruktan sil (Ack)
    await channel.BasicAckAsync(ea.DeliveryTag, false);
};

await channel.BasicConsumeAsync(queue: "hello-queue", autoAck: false, consumer: consumer);

```

### ▶️ Nasıl Çalıştırılır?

1. **Ayarlar:** `appsettings.json` dosyasını oluşturduğunuzdan emin olun.
2. **Subscriber'ı Başlat:**
```bash
cd ../RabbitMqStarterProject.Subscriber
dotnet run

```


3. **Publisher'ı Başlat:**
```bash
cd ../RabbitMqStarterProject.Publisher
dotnet run

```



---

**License:** MIT