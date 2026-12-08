import { ComponentFixture, TestBed } from '@angular/core/testing';
import { EmergencyAudit } from './emergency-audit';

describe('EmergencyAudit', () => {
  let component: EmergencyAudit;
  let fixture: ComponentFixture<EmergencyAudit>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EmergencyAudit],
    }).compileComponents();

    fixture = TestBed.createComponent(EmergencyAudit);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
