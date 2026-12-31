import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { LangService } from './lang.service';

@Component({
    selector: 'app-washing-home',
    template: `
    <div class="main-content">
      <div class="container-fluid">
        <div class="d-flex justify-content-between align-items-center mb-4">
          <h3>{{ lang.t('washingHome') }}</h3>
          <div>
            <button class="btn btn-outline-primary btn-sm mr-2" routerLink="/order-definition">{{ lang.t('orderDefinition') }}</button>
            <button class="btn btn-outline-primary btn-sm mr-2" routerLink="/machine-definition">{{ lang.t('machineDefinition') }}</button>
            <button class="btn btn-outline-primary btn-sm mr-2" routerLink="/defect-definition">{{ lang.t('defectDefinition') }}</button>
            <button class="btn btn-dark btn-sm" (click)="lang.toggleLang()">
              {{ lang.currentLang === 'tr' ? 'EN' : 'TR' }}
            </button>
          </div>
        </div>

        <p class="text-muted">{{ lang.t('selectSection') }}</p>

        <div class="row">
          <div class="col-md-6 col-lg-3 mb-4" *ngFor="let sec of sections">
            <div class="card text-center p-4" style="cursor: pointer; border: 2px solid #333;" (click)="goToControl(sec.code)">
              <h4 class="mb-0 font-weight-bold">{{ sec.label }}</h4>
            </div>
          </div>
        </div>
      </div>
    </div>
  `
})
export class WashingHomeComponent {
    sections = [
        { code: 'Zemin', label: 'ZEMİN' },
        { code: 'Random', label: 'RANDOM' },
        { code: 'E-flow', label: 'E-FLOW' },
        { code: 'Notr', label: 'NÖTR' }
    ];

    constructor(public lang: LangService, private router: Router) { }

    goToControl(sectionCode: string): void {
        this.router.navigate(['/control-start', sectionCode]);
    }
}