# Configuration Store

`.NET Aspire` + `DAPR` - Configuration Store

- [x] `Redis`

```yaml
apiVersion: dapr.io/v1alpha1
kind: Component
metadata:
  name: configstore
spec:
  type: configuration.redis
  version: v1
  metadata:
    - name: redisHost
      value: localhost:6500
    - name: redisPassword
      value: "localDev"
```

---
