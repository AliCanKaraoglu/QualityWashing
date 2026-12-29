import { Injectable } from '@angular/core';

@Injectable({
    providedIn: 'root'
})
export class LangService {
    currentLang: 'tr' | 'en' = (localStorage.getItem('qw_lang') as 'tr' | 'en') || 'tr';

    private dictionary: { [key: string]: { tr: string; en: string } } = {
        
        washingHome: { tr: 'Yıkama Bölümleri', en: 'Washing Sections' },
        selectSection: { tr: 'Kontrol Yapılacak Bölümü Seçin', en: 'Select Section for Quality Control' },
        orderDefinition: { tr: 'Order Tanımlama', en: 'Order Definition' },
        machineDefinition: { tr: 'Makine Tanımlama', en: 'Machine Definition' },
        defectDefinition: { tr: 'Hata Tanımlama', en: 'Defect Definition' },

        
        add: { tr: 'Ekle', en: 'Add' },
        update: { tr: 'Güncelle', en: 'Update' },
        cancel: { tr: 'İptal', en: 'Cancel' },
        edit: { tr: 'Düzenle', en: 'Edit' },
        delete: { tr: 'Sil', en: 'Delete' },
        actions: { tr: 'İşlemler', en: 'Actions' },
        yes: { tr: 'Evet', en: 'Yes' },
        no: { tr: 'Hayır', en: 'No' },

        
        orderNumber: { tr: 'Order Numarası', en: 'Order Number' },
        modelName: { tr: 'Model Adı', en: 'Model Name' },
        fabricType: { tr: 'Kumaş Cinsi', en: 'Fabric Type' },
        orderNumberImmutable: { tr: 'Order numarası sonradan değiştirilemez', en: 'Order number cannot be changed later' },

        
        machineName: { tr: 'Makine Adı', en: 'Machine Name' },
        machineType: { tr: 'Makine Cinsi', en: 'Machine Type' },
        Washing: { tr: 'Yıkama', en: 'Washing' },
        Drying: { tr: 'Kurutma', en: 'Drying' },
        Squeezing: { tr: 'Sıkma', en: 'Squeezing' },

        
        defectName: { tr: 'Hata Adı', en: 'Defect Name' },
        isDefect: { tr: 'Hata mı?', en: 'Is Defect?' },
        sortOrder: { tr: 'Sıra Numarası', en: 'Sort Order' },
        section: { tr: 'Bölüm', en: 'Section' },
        colorCode: { tr: 'Renk Kodu', en: 'Color Code' },

        
        controlStartTitle: { tr: 'Kalite Kontrol Başlat', en: 'Start Quality Control' },
        selectOrder: { tr: 'Order Seçimi', en: 'Select Order' },
        washingMachine: { tr: 'Yıkama Makinesi', en: 'Washing Machine' },
        dryingMachine: { tr: 'Kurutma Makinesi', en: 'Drying Machine' },
        squeezingMachine: { tr: 'Sıkma Makinesi', en: 'Squeezing Machine' },
        machineOperator: { tr: 'Makineci Adı', en: 'Machine Operator' },
        sectionManager: { tr: 'Bölüm Sorumlusu Adı', en: 'Section Manager' },
        totalProductCount: { tr: 'Toplam Ürün Adet', en: 'Total Product Count' },
        tarpaulinNumber: { tr: 'Branda Numarası', en: 'Tarpaulin Number' },
        shift: { tr: 'Vardiya', en: 'Shift' },
        dayShift: { tr: 'Gündüz', en: 'Day' },
        nightShift: { tr: 'Gece', en: 'Night' },
        startControlBtn: { tr: 'Kontrole Başla', en: 'Start Control' },
        allFieldsRequired: { tr: 'Lütfen tüm alanları doldurun!', en: 'Please fill in all fields!' },

        
        checkedCount: { tr: 'Kontrol Edilen Ürün Adet', en: 'Checked Product Count' },
        defectiveCount: { tr: 'Hatalı Ürün Adet', en: 'Defective Product Count' },
        count: { tr: 'Adet', en: 'Count' },
        percentage: { tr: 'Yüzde', en: 'Percentage' },
        total: { tr: 'Toplam', en: 'Total' },
        managerEvaluation: { tr: 'Bölüm Sorumlusu Değerlendirme (Max 250 karakter)', en: 'Section Manager Evaluation (Max 250 chars)' },
        sendToCompletion: { tr: 'Tamamlama Kontrole Gönder', en: 'Send to Completion Control' },
        sendToRepair: { tr: 'Tamire Gönder', en: 'Send to Repair' },
        ship: { tr: 'Sevk Et', en: 'Ship' },
        saveSuccess: { tr: 'Kayıt başarılı!', en: 'Saved successfully!' },
        returnHome: { tr: 'Anasayfaya Dön', en: 'Return to Home' },
        stayOnPage: { tr: 'Bu Sayfada Kal', en: 'Stay on This Page' },
        Passed: { tr: 'Geçti', en: 'Passed' },
        Failed: { tr: 'Kaldı', en: 'Failed' }
    };

    t(key: string): string {
        const entry = this.dictionary[key];
        return entry ? entry[this.currentLang] : key;
    }

    toggleLang(): void {
        this.currentLang = this.currentLang === 'tr' ? 'en' : 'tr';
        localStorage.setItem('qw_lang', this.currentLang);
    }
}