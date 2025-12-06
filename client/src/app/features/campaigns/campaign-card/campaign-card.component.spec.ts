import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CampaignCardComponent, CampaignCard } from './campaign-card.component';
import { TranslateModule } from '@ngx-translate/core';
import { HttpClientTestingModule } from '@angular/common/http/testing';

describe('CampaignCardComponent', () => {
  let component: CampaignCardComponent;
  let fixture: ComponentFixture<CampaignCardComponent>;

  beforeEach(async () => {
    TestBed.resetTestingModule();
    await TestBed.configureTestingModule({
      imports: [
        CampaignCardComponent,
        TranslateModule.forRoot(),
        HttpClientTestingModule
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(CampaignCardComponent);
    component = fixture.componentInstance;
  });

  afterEach(() => {
    TestBed.resetTestingModule();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should emit viewCampaign event when onViewCampaign is called', () => {
    const campaign: CampaignCard = {
      id: 'campaign-1',
      title: 'Test Campaign',
      description: 'Test Description',
      totalRaised: 5000,
      goal: 10000,
      currency: 'UAH',
      supporters: 10
    };

    component.campaign = campaign;
    let emittedValue: string | undefined;
    component.viewCampaign.subscribe(value => emittedValue = value);

    component.onViewCampaign();

    expect(emittedValue).toBe('campaign-1');
  });

  it('should emit donate event when onDonate is called', () => {
    const campaign: CampaignCard = {
      id: 'campaign-1',
      title: 'Test Campaign',
      description: 'Test Description',
      totalRaised: 5000,
      goal: 10000,
      currency: 'UAH',
      supporters: 10
    };

    component.campaign = campaign;
    let emittedValue: string | undefined;
    component.donate.subscribe(value => emittedValue = value);

    component.onDonate();

    expect(emittedValue).toBe('campaign-1');
  });

  it('should calculate progress percentage correctly', () => {
    const campaign: CampaignCard = {
      id: 'campaign-1',
      title: 'Test Campaign',
      description: 'Test Description',
      totalRaised: 5000,
      goal: 10000,
      currency: 'UAH',
      supporters: 10
    };

    component.campaign = campaign;
    const progressData = component.getCampaignForProgress();

    expect(progressData.currentAmount).toBe(5000);
    expect(progressData.targetAmount).toBe(10000);
    expect(progressData.progressPercentage).toBe(50);
  });

  it('should return 0 when goal is 0', () => {
    const campaign: CampaignCard = {
      id: 'campaign-1',
      title: 'Test Campaign',
      description: 'Test Description',
      totalRaised: 5000,
      goal: 0,
      currency: 'UAH',
      supporters: 10
    };

    component.campaign = campaign;
    const progressData = component.getCampaignForProgress();

    expect(progressData.progressPercentage).toBe(0);
  });

  it('should cap progress at 100% when raised exceeds goal', () => {
    const campaign: CampaignCard = {
      id: 'campaign-1',
      title: 'Test Campaign',
      description: 'Test Description',
      totalRaised: 15000,
      goal: 10000,
      currency: 'UAH',
      supporters: 10
    };

    component.campaign = campaign;
    const progressData = component.getCampaignForProgress();

    expect(progressData.progressPercentage).toBe(100);
  });
});

