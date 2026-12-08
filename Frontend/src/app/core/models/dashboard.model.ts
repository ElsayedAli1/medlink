export interface Stat {
  key: string;
  label: string;
  value: number;
  tone: 'default' | 'danger';
}

export interface Activity {
  at: string;
  title: string;
  subtitle: string | null;
  isEmergency: boolean;
}

export interface Dashboard {
  role: string;
  stats: Stat[];
  recentTitle: string;
  recent: Activity[];
  alert: string | null;
}