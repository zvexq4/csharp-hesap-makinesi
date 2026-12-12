# C# Hesap Makinesi

C# ile yazılmış, konsolda çalışan bir hesap makinesi. C# öğrenme sürecimin ilk projesi.

## Özellikler

- Dört işlem: toplama, çıkarma, çarpma, bölme
- Hatalı girişe karşı koruma: sayı yerine harf girilirse program çökmez, tekrar sorar
- Sıfıra bölme kontrolü
- İşlem geçmişi: yapılan tüm işlemleri listeler (`g`)
- Geçmişi temizleme (`t`)
- Kullanıcı çıkana kadar çalışmaya devam eder (`q`)

## Kullanım

```
hangi işlem yapılacak +,-,*,/ veya çıkmak için q geçmiş için g
+
Bir sayı giriniz
5
bir sayı daha giriniz
3
Toplam 8
```

## Çalıştırma

[.NET SDK](https://dotnet.microsoft.com/download) kurulu olmalı.

```bash
git clone git@github.com:KULLANICIADIN/csharp-hesap-makinesi.git
cd csharp-hesap-makinesi
dotnet run
```

## Bu projede kullandıklarım

- `double.TryParse` ile güvenli girdi okuma
- `while` döngüsü, `break` ve `continue`
- `switch` ile işlem seçimi
- Metotlar (`SayiOku`)
- `List<string>` ile işlem geçmişi
- Nullable tipler (`string?`)