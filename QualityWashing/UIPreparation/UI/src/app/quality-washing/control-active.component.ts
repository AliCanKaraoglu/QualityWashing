import { Component, OnInit, OnDestroy } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { QualityWashingService } from './quality-washing.service';
import { LangService } from './lang.service';
import { StopwatchService } from './stopwatch.service';

@Component({
    selector: 'app-control-active',
    template: `
    <div class="main-content" *ngIf="summary">
      <div class="container-fluid">
        <!-- Ust Bilgi Cubugu -->
        <div class="card p-3 mb-3">
          <div class="d-flex flex-wrap justify-content-between align-items-center">
            <div class="d-flex flex-wrap">
              <span class="badge badge-secondary p-2 mr-2 mb-1" style="font-size: 14px;">
                {{ lang.t('totalProductCount') }}: {{ summary.totalProductCount }}
              </span>
              <span class="badge badge-secondary p-2 mr-2 mb-1" style="font-size: 14px;">
                {{ lang.t('orderNumber') }}: {{ summary.orderNumber }}
              </span>
              <span class="badge badge-info p-2 mr-2 mb-1" style="font-size: 14px;">
                {{ lang.t('checkedCount') }}: {{ summary.checkedCount }}
              </span>
              <span class="badge badge-danger p-2 mr-2 mb-1" style="font-size: 14px;">
                {{ lang.t('defectiveCount') }}: {{ summary.defectiveCount }}
              </span>
              <span class="badge badge-dark p-2 mr-2 mb-1" style="font-size: 14px;">
                {{ stopwatch.getFormattedTime() }}
              </span>
            </div>
            <button class="btn btn-dark btn-sm" (click)="lang.toggleLang()">
              {{ lang.currentLang === 'tr' ? 'EN' : 'TR' }}
            </button>
          </div>
        </div>

        <!-- 2 Bolumlu Orta Alan -->
        <div class="row">
          <!-- Sol Taraf: Secilen Hatalar Tablosu -->
          <div class="col-md-5 mb-3">
            <div class="card p-3 h-100">
              <table class="table table-bordered table-sm mb-0">
                <thead>
                  <tr>
                    <th>{{ lang.t('defectName') }}</th>
                    <th>{{ lang.t('count') }}</th>
                    <th>{{ lang.t('percentage') }}</th>
                    <th>{{ lang.t('delete') }}</th>
                  </tr>
                </thead>
                <tbody>
                  <tr *ngFor="let item of summary.items">
                    <td>{{ item.defectName }}</td>
                    <td>{{ item.count }}</td>
                    <td>{{ item.percentage }}%</td>
                    <td>
                      <button class="btn btn-danger btn-sm py-0 px-2" (click)="removeDefect(item.defectId)">
                        {{ lang.t('delete') }}
                      </button>
                    </td>
                  </tr>
                </tbody>
                <tfoot>
                  <tr class="font-weight-bold table-light">
                    <td>{{ lang.t('total') }}</td>
                    <td>{{ summary.defectiveCount }}</td>
                    <td colspan="2">{{ summary.totalDefectPercentage }}%</td>
                  </tr>
                </tfoot>
              </table>
            </div>
          </div>

          <!-- Sag Taraf: Numpad Tarzi Hata Kutucuklari -->
          <div class="col-md-7 mb-3">
            <div class="card p-3 h-100">
              <div style="display: grid; grid-template-columns: repeat(3, 1fr); gap: 10px;">
                <button
                  *ngFor="let d of sectionDefects; let i = index"
                  (click)="addDefect(d.id)"
                  style="padding: 18px 8px; font-weight: bold; cursor: pointer; border-radius: 6px; color: #000;"
                  [ngStyle]="{
                    'grid-column': i === 0 ? 'span 3' : 'auto',
                    'background-color': d.colorCode,
                    'border': d.isDefect ? '4px solid red' : '4px solid green'
                  }">
                  {{ d.defectName }}
                </button>
              </div>
            </div>
          </div>
        </div>

        <!-- Alt Kisim: Bolum Sorumlusu Degerlendirme ve 3 Bitirme Butonu -->
        <div class="card p-3 mt-2">
          <div class="form-group">
            <label class="font-weight-bold">{{ lang.t('managerEvaluation') }}</label>
            <textarea class="form-control" rows="2" maxlength="250" [(ngModel)]="managerEvaluation"></textarea>
            <small class="text-muted">{{ managerEvaluation.length }} / 250</small>
          </div>

          <div class="d-flex flex-wrap justify-content-end mt-2">
            <button class="btn btn-warning mr-2 mb-2" (click)="finish('SendToCompletionControl')">
              {{ lang.t('sendToCompletion') }}
            </button>
            <button class="btn btn-info mr-2 mb-2" (click)="finish('SendToRepair')">
              {{ lang.t('sendToRepair') }}
            </button>
            <button class="btn btn-success mb-2" (click)="finish('Ship')">
              {{ lang.t('ship') }}
            </button>
          </div>
        </div>
      </div>
    </div>

    <!-- Kayit Basarili Pop-up -->
    <div *ngIf="showSuccessPopup"
         style="position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(0,0,0,0.55); display: flex; align-items: center; justify-content: center; z-index: 9999;">
      <div class="card p-4 text-center" style="min-width: 340px; max-width: 450px;">
        <h4 class="text-success font-weight-bold mb-2">{{ lang.t('saveSuccess') }}</h4>
        <p class="mb-3" style="font-size: 16px;">
          <strong>{{ lang.t(lastResultStatus) }}</strong> ({{ lastDefectPercentage }}%) - {{ stopwatch.getFormattedTime() }}
        </p>
        <div class="d-flex justify-content-center">
          <button class="btn btn-primary mr-2" (click)="goHome()">{{ lang.t('returnHome') }}</button>
          <button class="btn btn-secondary" (click)="stayHere()">{{ lang.t('stayOnPage') }}</button>
        </div>
      </div>
    </div>
  `
})
export class ControlActiveComponent implements OnInit, OnDestroy {
    controlId = 0;
    summary: any = null;
    sectionDefects: any[] = [];
    managerEvaluation = '';

    showSuccessPopup = false;
    lastResultStatus = '';
    lastDefectPercentage = 0;

    constructor(
        private route: ActivatedRoute,
        private router: Router,
        private service: QualityWashingService,
        public stopwatch: StopwatchService,
        public lang: LangService
    ) { }

    ngOnInit(): void {
        this.controlId = Number(this.route.snapshot.paramMap.get('controlId'));
        this.stopwatch.resume();

        this.service.getControlSummary(this.controlId).subscribe(res => {
            this.summary = res;
            this.service.getDefects(res.section).subscribe(defects => {
                this.sectionDefects = defects;
            });
        });
    }

    ngOnDestroy(): void {
        this.stopwatch.pause();
    }

    addDefect(defectId: number): void {
        if (this.summary && this.summary.checkedCount >= this.summary.totalProductCount) {
            alert('Checked product count cannot exceed total product count.');
            return;
        }

        this.service.addControlDefect(this.controlId, defectId).subscribe(res => {
            this.summary = res;
        }, err => {
            alert(err.error || 'Error');
        });
    }

    removeDefect(defectId: number): void {
        this.service.removeControlDefect(this.controlId, defectId).subscribe(() => {
            this.service.getControlSummary(this.controlId).subscribe(res => {
                this.summary = res;
            });
        }, err => {
            alert(err.error || 'Error');
        });
    }

    finish(decision: string): void {
        
        this.stopwatch.pause();

        const payload = {
            durationSeconds: this.stopwatch.elapsedSeconds,
            managerEvaluation: this.managerEvaluation,
            decision: decision
        };

        this.service.finishControl(this.controlId, payload).subscribe(res => {
            this.lastResultStatus = res.resultStatus;
            this.lastDefectPercentage = res.totalDefectPercentage;
            this.showSuccessPopup = true;
        }, err => {
            
            this.stopwatch.resume();
            alert(err.error || 'Error');
        });
    }

    goHome(): void {
        this.showSuccessPopup = false;
        this.stopwatch.reset();
        this.router.navigate(['/washing-home']);
    }

    stayHere(): void {
        
        this.showSuccessPopup = false;
        this.stopwatch.resume();
    }
}