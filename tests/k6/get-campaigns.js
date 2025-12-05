import http from 'k6/http';
import { check, sleep } from 'k6';

export const options = {
  vus: 20,
  duration: '30s',
  thresholds: {
    http_req_duration: ['p(95)<500'],
    http_req_failed: ['rate<0.01']
  }
};

const BASE_URL = __ENV.BASE_URL || 'https://localhost:5001';

export default function () {
  const response = http.get(`${BASE_URL}/api/campaigns`);

  check(response, {
    'status is 200': (r) => r.status === 200
  });

  sleep(1);
}

