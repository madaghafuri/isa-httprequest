   define("SystemDesigner", ["SystemDesignerResources", "RightUtilities"], function(resources, RightUtilities) {
	return {
		attributes: {
			"CanManageIntegrationLogSection": {
				dataValueType: Terrasoft.DataValueType.BOOLEAN
			}
		},
		methods: {
			
			getOperationRightsDecoupling: function() {
				const rights = this.callParent(arguments);
				rights["navigateToIntegrationLogSection"] = "CanManageIntegrationLogSection";
				
				return rights;
			},
			
			navigateToIntegrationLogSection: function() {
				this.openSection("ISAIntegrationLog117bb4feSection");
			}
		},
		diff: [
			{
				"operation": "insert",
				"propertyName": "items",
				"parentName": "ProcessTile",
				"name": "IntegrationLog",
				"values": {
					"itemType": Terrasoft.ViewItemType.LINK,
					"caption": {"bindTo": "Resources.Strings.IntegrationLogLinkCaption"},
					"tag": "navigateToIntegrationLogSection",
					"click": {"bindTo": "invokeOperation"}
				}
			},
		]
	};
});
